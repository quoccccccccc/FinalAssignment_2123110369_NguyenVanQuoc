using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyApp.UI.WinForms.Forms
{
    public partial class InvoiceForm : Form
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IContractService _contractService;
        private readonly IUtilityMeterService _utilityMeterService;

        private const decimal ELECTRIC_PRICE = 3500;
        private const decimal WATER_PRICE = 10000;
        private bool _isBusy = false;

        public InvoiceForm()
        {
            InitializeComponent();

            // Khởi tạo Service từ DI Container
            _invoiceService = Program.ServiceProvider.GetRequiredService<IInvoiceService>();
            _contractService = Program.ServiceProvider.GetRequiredService<IContractService>();
            _utilityMeterService = Program.ServiceProvider.GetRequiredService<IUtilityMeterService>();

            this.Load += InvoiceForm_Load;

            // Đăng ký sự kiện thay đổi giá trị để tự động cập nhật
            numMonth.ValueChanged += async (s, e) => { if (!_isBusy) await RefreshDataAfterChange(); };
            numYear.ValueChanged += async (s, e) => { if (!_isBusy) await RefreshDataAfterChange(); };
            cboContract.SelectedIndexChanged += async (s, e) => { if (!_isBusy) await HandleDataMapping(); };

            // Tính toán tổng tiền khi nhập liệu
            txtRoomFee.TextChanged += (s, e) => CalculateTotal();
            txtElectricFee.TextChanged += (s, e) => CalculateTotal();
            txtWaterFee.TextChanged += (s, e) => CalculateTotal();
        }

        private async void InvoiceForm_Load(object sender, EventArgs e)
        {
            _isBusy = true;
            try
            {
                SetupFormUI();

                // FIX LỖI THREADING: Load dữ liệu tuần tự từng bước
                var contracts = await _contractService.GetAllAsync();
                var meters = await _utilityMeterService.GetAllAsync();

                // Cấu hình ComboBox Hợp đồng
                cboContract.DataSource = contracts.ToList();
                cboContract.DisplayMember = "DisplayText"; // Khớp với property trong Entity Contract
                cboContract.ValueMember = "Id";
                cboContract.SelectedIndex = -1;

                // Cấu hình ComboBox Chỉ số điện nước
                cboUtilityMeter.DataSource = meters.ToList();
                cboUtilityMeter.DisplayMember = "Id";
                cboUtilityMeter.ValueMember = "Id";
                cboUtilityMeter.SelectedIndex = -1;

                // Hiển thị danh sách hóa đơn lên Grid
                await RefreshGridInternal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _isBusy = false; }
        }

        private void SetupFormUI()
        {
            numMonth.Value = DateTime.Now.Month;
            numYear.Value = DateTime.Now.Year;
            txtTotal.ReadOnly = true;
            txtTotal.BackColor = Color.LightYellow;
            dgvInvoices.ReadOnly = true;
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task RefreshDataAfterChange()
        {
            await HandleDataMapping();
            await RefreshGridInternal();
        }

        private async Task HandleDataMapping()
        {
            if (cboContract.SelectedValue == null || !(cboContract.SelectedValue is int contractId)) return;

            try
            {
                var contracts = await _contractService.GetAllAsync();
                var selectedContract = contracts.FirstOrDefault(c => c.Id == contractId);

                if (selectedContract != null)
                {
                    // Tự động điền giá phòng
                    if (selectedContract.Room != null)
                        txtRoomFee.Text = selectedContract.Room.Price.ToString("F0");

                    // Tìm chỉ số điện nước khớp với tháng/năm và phòng
                    var allMeters = await _utilityMeterService.GetAllAsync();
                    var matchedMeter = allMeters.FirstOrDefault(m =>
                        m.RoomId == selectedContract.RoomId &&
                        m.Month == (int)numMonth.Value &&
                        m.Year == (int)numYear.Value);

                    if (matchedMeter != null)
                    {
                        cboUtilityMeter.SelectedValue = matchedMeter.Id;
                        decimal electricUsed = (decimal)(matchedMeter.ElectricNew - matchedMeter.ElectricOld);
                        txtElectricFee.Text = (electricUsed * ELECTRIC_PRICE).ToString("F0");
                        decimal waterUsed = (decimal)(matchedMeter.WaterNew - matchedMeter.WaterOld);
                        txtWaterFee.Text = (waterUsed * WATER_PRICE).ToString("F0");
                    }
                    else
                    {
                        cboUtilityMeter.SelectedIndex = -1;
                        txtElectricFee.Text = "0";
                        txtWaterFee.Text = "0";
                    }
                }
            }
            catch { }
        }

        private async Task RefreshGridInternal()
        {
            try
            {
                var invoices = await _invoiceService.GetByPeriodAsync((int)numMonth.Value, (int)numYear.Value);

                // FIX LỖI HIỂN THỊ NAMESPACE: Sử dụng Select để định dạng lại dữ liệu hiển thị
                var displayData = invoices.Select(i => new
                {
                    MaHD = i.Id,
                    Phong = i.Contract?.DisplayText ?? $"HĐ {i.ContractId}",
                    Thang = i.Month,
                    Nam = i.Year,
                    TienPhong = i.RoomFee,
                    TienDien = i.ElectricFee,
                    TienNuoc = i.WaterFee,
                    TongTien = i.Total,
                    TrangThai = i.Paid ? "Đã thanh toán" : "Chưa thanh toán"
                }).ToList();

                dgvInvoices.DataSource = null;
                dgvInvoices.DataSource = displayData;

                // Định dạng hiển thị tiền tệ
                if (dgvInvoices.Columns["TongTien"] != null)
                    dgvInvoices.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                if (dgvInvoices.Columns["TienPhong"] != null)
                    dgvInvoices.Columns["TienPhong"].DefaultCellStyle.Format = "N0";
            }
            catch { }
        }

        private void CalculateTotal()
        {
            decimal total = GetDecimal(txtRoomFee.Text) + GetDecimal(txtElectricFee.Text) + GetDecimal(txtWaterFee.Text);
            txtTotal.Text = total.ToString("N0");
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboContract.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Hợp đồng!", "Thông báo");
                return;
            }

            try
            {
                var invoice = new Invoice
                {
                    ContractId = (int)cboContract.SelectedValue,
                    UtilityMeterId = (int)(cboUtilityMeter.SelectedValue ?? 0),
                    Month = (int)numMonth.Value,
                    Year = (int)numYear.Value,
                    RoomFee = GetDecimal(txtRoomFee.Text),
                    ElectricFee = GetDecimal(txtElectricFee.Text),
                    WaterFee = GetDecimal(txtWaterFee.Text),
                    Total = GetDecimal(txtTotal.Text),
                    Paid = chkPaid.Checked,
                    CreatedAt = DateTime.Now
                };

                await _invoiceService.CreateAsync(invoice);
                MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo");

                await RefreshGridInternal();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private decimal GetDecimal(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            return decimal.TryParse(input.Replace(",", "").Replace(".", ""), out var val) ? val : 0;
        }

        private void ClearForm()
        {
            txtRoomFee.Clear();
            txtElectricFee.Clear();
            txtWaterFee.Clear();
            txtTotal.Clear();
            chkPaid.Checked = false;
            cboContract.SelectedIndex = -1;
            cboUtilityMeter.SelectedIndex = -1;
        }
    }
}