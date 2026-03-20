using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;
using System.Data;
using System.Text;

namespace MyApp.UI.WinForms.Forms
{
    public partial class UtilityMeterForm : Form
    {
        private readonly IUtilityMeterService _utilityMeterService;
        private readonly IRoomService _roomService;

        private bool _isInternalLoading = true;
        private const decimal DEFAULT_ELECTRIC_PRICE = 3500;
        private const decimal DEFAULT_WATER_PRICE = 10000;

        // ⭐ CẤU HÌNH PHÂN TRANG
        private int _currentPage = 1;
        private int _pageSize = 15;
        private int _totalItems = 0;
        private List<UtilityMeter> _allMetersData = new List<UtilityMeter>();

        public UtilityMeterForm()
        {
            InitializeComponent();
            _utilityMeterService = Program.ServiceProvider.GetRequiredService<IUtilityMeterService>();
            _roomService = Program.ServiceProvider.GetRequiredService<IRoomService>();

            InitControls();
            InitializeData();
        }

        private void InitControls()
        {
            numMonth.Value = DateTime.Now.Month;
            numYear.Value = DateTime.Now.Year;

            // Sự kiện tính toán Preview
            txtElectricNew.TextChanged += (s, e) => UpdatePreview();
            txtElectricPrice.TextChanged += (s, e) => UpdatePreview();
            txtWaterNew.TextChanged += (s, e) => UpdatePreview();
            txtWaterPrice.TextChanged += (s, e) => UpdatePreview();

            cboRoom.SelectedIndexChanged += cboRoom_SelectedIndexChanged;

            // ⭐ Sự kiện Phân trang & Export
            btnNext.Click += (s, e) => { if (_currentPage * _pageSize < _totalItems) { _currentPage++; DisplayDataPage(); } };
            btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; DisplayDataPage(); } };
            btnExport.Click += btnExport_Click;
        }

        private void UpdatePreview()
        {
            try
            {
                decimal.TryParse(txtElectricOld.Text, out decimal eOld);
                decimal.TryParse(txtElectricNew.Text, out decimal eNew);
                decimal.TryParse(txtElectricPrice.Text, out decimal ePrice);

                decimal eUsage = (eNew > eOld) ? (eNew - eOld) : 0;
                decimal eSubTotal = eUsage * ePrice;
                lblElectricSubTotal.Text = $"Sử dụng: {eUsage} kWh - Thành tiền: {eSubTotal:N0} VNĐ";

                decimal.TryParse(txtWaterOld.Text, out decimal wOld);
                decimal.TryParse(txtWaterNew.Text, out decimal wNew);
                decimal.TryParse(txtWaterPrice.Text, out decimal wPrice);

                decimal wUsage = (wNew > wOld) ? (wNew - wOld) : 0;
                decimal wSubTotal = wUsage * wPrice;
                lblWaterSubTotal.Text = $"Sử dụng: {wUsage} m3 - Thành tiền: {wSubTotal:N0} VNĐ";

                lblTotalPreview.Text = $"TỔNG CỘNG: {(eSubTotal + wSubTotal):N0} VNĐ";
            }
            catch { }
        }

        private async void InitializeData()
        {
            try
            {
                _isInternalLoading = true;
                await LoadRooms();
                await LoadMeters(); // Tải toàn bộ để phân trang Client-side
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi nạp dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isInternalLoading = false;
                if (cboRoom.SelectedValue is int roomId)
                {
                    await AutoFillOldUtilityMeters(roomId);
                }
            }
        }

        private async Task LoadRooms()
        {
            var rooms = await _roomService.GetAllAsync();
            cboRoom.DataSource = rooms;
            cboRoom.DisplayMember = "RoomCode";
            cboRoom.ValueMember = "Id";
        }

        private async Task LoadMeters()
        {
            var meters = await _utilityMeterService.GetAllAsync();
            _allMetersData = meters.OrderByDescending(x => x.Year).ThenByDescending(x => x.Month).ToList();
            _totalItems = _allMetersData.Count;
            _currentPage = 1;

            DisplayDataPage();
        }

        // ⭐ Hàm hiển thị dữ liệu theo trang
        private void DisplayDataPage()
        {
            var pagedData = _allMetersData
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            dgvMeters.DataSource = null;
            dgvMeters.DataSource = pagedData;

            int totalPages = (int)Math.Ceiling((double)_totalItems / _pageSize);
            lblPageInfo.Text = $"Trang {_currentPage} / {(totalPages == 0 ? 1 : totalPages)}";
        }

        // ⭐ Hàm Export CSV (Không cần thư viện ngoài)
        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                using SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = $"BaoCao_DienNuoc_{DateTime.Now:yyyyMMdd}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("PhongID,Thang,Nam,DienCu,DienMoi,GiaDien,NuocCu,NuocMoi,GiaNuoc");

                    foreach (var m in _allMetersData)
                    {
                        sb.AppendLine($"{m.RoomId},{m.Month},{m.Year},{m.ElectricOld},{m.ElectricNew},{m.ElectricPrice},{m.WaterOld},{m.WaterNew},{m.WaterPrice}");
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
        }

        private async void cboRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInternalLoading || cboRoom.SelectedValue == null) return;
            if (cboRoom.SelectedValue is int roomId)
            {
                await AutoFillOldUtilityMeters(roomId);
            }
        }

        private async Task AutoFillOldUtilityMeters(int roomId)
        {
            try
            {
                var lastMeter = _allMetersData.Where(m => m.RoomId == roomId)
                                         .OrderByDescending(m => m.Year)
                                         .ThenByDescending(m => m.Month)
                                         .FirstOrDefault();

                if (lastMeter != null)
                {
                    txtElectricOld.Text = lastMeter.ElectricNew.ToString();
                    txtWaterOld.Text = lastMeter.WaterNew.ToString();
                    txtElectricPrice.Text = lastMeter.ElectricPrice.ToString();
                    txtWaterPrice.Text = lastMeter.WaterPrice.ToString();
                }
                else
                {
                    txtElectricOld.Text = "0";
                    txtWaterOld.Text = "0";
                    txtElectricPrice.Text = DEFAULT_ELECTRIC_PRICE.ToString();
                    txtWaterPrice.Text = DEFAULT_WATER_PRICE.ToString();
                }
                UpdatePreview();
            }
            catch { }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int eOld, out int eNew, out decimal ePrice,
                               out int wOld, out int wNew, out decimal wPrice)) return;

            int roomId = (int)cboRoom.SelectedValue;
            int month = (int)numMonth.Value;
            int year = (int)numYear.Value;

            try
            {
                if (_allMetersData.Any(m => m.RoomId == roomId && m.Month == month && m.Year == year))
                {
                    MessageBox.Show($"Phòng này đã nhập chỉ số cho tháng {month}/{year} rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var meter = new UtilityMeter
                {
                    RoomId = roomId,
                    Month = month,
                    Year = year,
                    ElectricOld = eOld,
                    ElectricNew = eNew,
                    ElectricPrice = ePrice,
                    WaterOld = wOld,
                    WaterNew = wNew,
                    WaterPrice = wPrice
                };

                await _utilityMeterService.CreateAsync(meter);
                MessageBox.Show("Lưu chỉ số thành công!", "Thông báo");

                await LoadMeters();
                ClearFormAfterSave();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private bool ValidateInput(out int eOld, out int eNew, out decimal ePrice,
                                   out int wOld, out int wNew, out decimal wPrice)
        {
            eOld = eNew = wOld = wNew = 0; ePrice = wPrice = 0;
            bool isElectricValid = int.TryParse(txtElectricOld.Text, out eOld) && int.TryParse(txtElectricNew.Text, out eNew) && decimal.TryParse(txtElectricPrice.Text, out ePrice);
            bool isWaterValid = int.TryParse(txtWaterOld.Text, out wOld) && int.TryParse(txtWaterNew.Text, out wNew) && decimal.TryParse(txtWaterPrice.Text, out wPrice);

            if (!isElectricValid || !isWaterValid) { MessageBox.Show("Dữ liệu nhập sai định dạng."); return false; }
            if (eNew < eOld || wNew < wOld) { MessageBox.Show("Số mới không được nhỏ hơn số cũ."); return false; }
            return true;
        }

        private void ClearFormAfterSave()
        {
            txtElectricNew.Clear();
            txtWaterNew.Clear();
            txtElectricNew.Focus();
        }
    }
}