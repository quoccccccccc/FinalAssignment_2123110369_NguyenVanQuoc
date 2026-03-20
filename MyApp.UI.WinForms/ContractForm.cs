using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;
using MyApp.Domain.Enums;

namespace MyApp.UI.WinForms.Forms
{
    public partial class ContractForm : Form
    {
        private readonly IContractService _contractService;
        private readonly IRoomService _roomService;
        private readonly ITenantService _tenantService;

        private int _selectedContractId = 0;

        // ===== PAGING =====
        private List<dynamic> _allContractViews = new();
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalPages = 1;

        public ContractForm(
            IContractService contractService,
            IRoomService roomService,
            ITenantService tenantService)
        {
            InitializeComponent();

            _contractService = contractService;
            _roomService = roomService;
            _tenantService = tenantService;

            Load += ContractForm_Load;

            btnPrev.Click += btnPrev_Click;
            btnNext.Click += btnNext_Click;
        }

        // ================= FORM LOAD =================
        private async void ContractForm_Load(object? sender, EventArgs e)
        {
            LoadStatus();
            await LoadTenantsAsync();
            await LoadRoomsAsync();
            await LoadContractsAsync();
            ResetUI();
        }

        // ================= LOAD ROOMS =================
        private async Task LoadRoomsAsync()
        {
            var rooms = await _roomService.GetAllAsync();

            cboRoom.DataSource = rooms
                .Where(r => r.Status == RoomStatus.Empty)
                .ToList();

            cboRoom.DisplayMember = "RoomCode";
            cboRoom.ValueMember = "Id";
        }

        // ================= LOAD TENANTS (CHƯA CÓ PHÒNG) =================
        private async Task LoadTenantsAsync()
        {
            var tenants = await _tenantService.GetAllAsync();
            var contracts = await _contractService.GetAllAsync();

            var tenantHasActiveContractIds = contracts
                .Where(c => c.Status == ContractStatus.Active)
                .SelectMany(c => c.ContractTenants!)
                .Select(ct => ct.TenantId)
                .Distinct()
                .ToHashSet();

            var availableTenants = tenants
                .Where(t => !tenantHasActiveContractIds.Contains(t.Id))
                .ToList();

            cboTenant.DataSource = availableTenants;
            cboTenant.DisplayMember = "FullName";
            cboTenant.ValueMember = "Id";
        }

        // ================= STATUS =================
        private void LoadStatus()
        {
            cboStatus.DataSource = Enum.GetValues(typeof(ContractStatus));
            cboStatus.Enabled = false;
        }

        // ================= LOAD GRID =================
        private async Task LoadContractsAsync()
        {
            dgvContracts.AutoGenerateColumns = false;
            dgvContracts.Columns.Clear();

            dgvContracts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 60
            });

            dgvContracts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Room",
                DataPropertyName = "Room",
                HeaderText = "Phòng"
            });

            dgvContracts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tenant",
                DataPropertyName = "Tenant",
                HeaderText = "Người thuê"
            });

            dgvContracts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StartDate",
                DataPropertyName = "StartDate",
                HeaderText = "Bắt đầu"
            });

            dgvContracts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EndDate",
                DataPropertyName = "EndDate",
                HeaderText = "Kết thúc"
            });

            dgvContracts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                DataPropertyName = "Status",
                HeaderText = "Trạng thái"
            });

            var data = (await _contractService.GetAllAsync())
                .Select(c => new
                {
                    c.Id,
                    Room = c.Room?.RoomCode ?? "N/A",
                    Tenant = c.ContractTenants?
                        .FirstOrDefault(ct => ct.IsRepresentative)?
                        .Tenant.FullName ?? "N/A",
                    StartDate = c.StartDate.ToShortDateString(),
                    EndDate = c.EndDate.ToShortDateString(),
                    Status = c.Status.ToString()
                })
                .ToList();

            dgvContracts.DataSource = data;

            _allContractViews = data.Cast<dynamic>().ToList();

            _totalPages = (int)Math.Ceiling(
                (double)_allContractViews.Count / _pageSize);

            _currentPage = 1;
            LoadContractsByPage();
        }

        private void LoadContractsByPage()
        {
            var pageData = _allContractViews
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            dgvContracts.DataSource = pageData;

            lblPage.Text = $"Trang {_currentPage} / {_totalPages}";

            foreach (DataGridViewRow row in dgvContracts.Rows)
            {
                if (row.Cells["Status"].Value?.ToString()
                    == ContractStatus.Ended.ToString())
                {
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }
        }

        private void btnPrev_Click(object? sender, EventArgs e)
        {
            if (_currentPage <= 1) return;
            _currentPage--;
            LoadContractsByPage();
        }

        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (_currentPage >= _totalPages) return;
            _currentPage++;
            LoadContractsByPage();
        }

        // ================= DOUBLE CLICK = EDIT =================
        private async void dgvContracts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _selectedContractId =
                (int)dgvContracts.Rows[e.RowIndex].Cells["Id"].Value;

            var contract = await _contractService.GetByIdAsync(_selectedContractId);
            if (contract == null)
            {
                MessageBox.Show("Không tìm thấy hợp đồng");
                return;
            }

            if (contract.Status == ContractStatus.Ended)
            {
                MessageBox.Show("Hợp đồng đã kết thúc, không thể chỉnh sửa");
                return;
            }

            var representative = contract.ContractTenants?
                .FirstOrDefault(ct => ct.IsRepresentative);

            if (representative == null)
            {
                MessageBox.Show(
                    "Hợp đồng không có người đại diện.\n" +
                    "Dữ liệu bị lỗi, vui lòng tạo lại hợp đồng.",
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            cboRoom.Enabled = false;
            cboTenant.Enabled = false;

            cboRoom.SelectedValue = contract.RoomId;
            cboTenant.SelectedValue = representative.TenantId;

            dtpStartDate.Value = contract.StartDate;
            dtpEndDate.Value = contract.EndDate;
            txtDeposit.Text = contract.Deposit.ToString();
            cboStatus.SelectedItem = contract.Status;

            btnAdd.Text = "CẬP NHẬT HỢP ĐỒNG";
        }

        // ================= CREATE / UPDATE =================
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDeposit.Text, out var deposit))
            {
                MessageBox.Show("Tiền cọc không hợp lệ");
                return;
            }

            if (_selectedContractId == 0)
            {
                await _contractService.CreateAsync(new Contract
                {
                    RoomId = (int)cboRoom.SelectedValue,
                    StartDate = dtpStartDate.Value.Date,
                    EndDate = dtpEndDate.Value.Date,
                    Deposit = deposit,
                    Status = ContractStatus.Active,
                    ContractTenants = new List<ContractTenant>
                    {
                        new ContractTenant
                        {
                            TenantId = (int)cboTenant.SelectedValue,
                            IsRepresentative = true
                        }
                    }
                });

                MessageBox.Show("Tạo hợp đồng thành công");
            }
            else
            {
                var contract = await _contractService.GetByIdAsync(_selectedContractId);
                if (contract == null) return;

                contract.StartDate = dtpStartDate.Value.Date;
                contract.EndDate = dtpEndDate.Value.Date;
                contract.Deposit = deposit;

                await _contractService.UpdateAsync(contract);
                MessageBox.Show("Cập nhật hợp đồng thành công");
            }

            await ResetFormAsync();
        }

        // ================= END CONTRACT =================
        private async void btnEndContract_Click(object sender, EventArgs e)
        {
            if (_selectedContractId == 0)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng");
                return;
            }

            if (MessageBox.Show(
                "Kết thúc hợp đồng này?",
                "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            await _contractService.EndContractAsync(_selectedContractId);
            MessageBox.Show("Đã kết thúc hợp đồng");

            await ResetFormAsync();
        }

        // ================= RESET =================
        private async Task ResetFormAsync()
        {
            ResetUI();
            await LoadTenantsAsync();
            await LoadRoomsAsync();
            await LoadContractsAsync();
        }

        private void ResetUI()
        {
            _selectedContractId = 0;

            cboRoom.Enabled = true;
            cboTenant.Enabled = true;

            txtDeposit.Clear();
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddMonths(1);

            cboStatus.SelectedItem = ContractStatus.Active;
            btnAdd.Text = "TẠO HỢP ĐỒNG";
        }
    }
}
