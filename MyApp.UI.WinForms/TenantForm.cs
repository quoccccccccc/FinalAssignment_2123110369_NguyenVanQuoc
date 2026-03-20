using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MyApp.UI.WinForms.Forms
{
    public partial class TenantForm : Form
    {
        private readonly ITenantService _tenantService;

        private int _selectedId = 0;

        // ===== STATE CONTROL =====
        private bool _isLoading = false;

        // ===== PAGING =====
        private List<Tenant> _allTenants = new();
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalPages = 1;

        public TenantForm(ITenantService tenantService)
        {
            InitializeComponent();
            _tenantService = tenantService;

            // EVENTS
            Load += TenantForm_Load;
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnPrev.Click += btnPrev_Click;
            btnNext.Click += btnNext_Click;
            btnExportExcel.Click += btnExportExcel_Click;
        }

        // ================= LOAD =================
        private async void TenantForm_Load(object sender, EventArgs e)
        {
            if (_isLoading) return;

            _isLoading = true;
            btnDelete.Enabled = false;

            try
            {
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task LoadDataAsync()
        {
            _allTenants = await _tenantService.GetAllAsync();
            _currentPage = 1;
            ApplyFilterPaging();
        }

        // ================= SEARCH CORE =================
        private static string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";

            input = input.ToLowerInvariant().Trim();
            var normalized = input.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                if (Char.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static string GetInitials(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            return string.Concat(
                input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                     .Select(w => w[0])
            );
        }

        // ================= FILTER + PAGING =================
        private void ApplyFilterPaging()
        {
            if (_isLoading) return;

            var rawKeyword = txtSearch.Text.Trim();
            var keyword = NormalizeText(rawKeyword);

            var filtered = _allTenants.Where(t =>
            {
                var fullName = NormalizeText(t.FullName ?? "");
                var name = NormalizeText(t.Name ?? "");
                var cccd = t.CCCD ?? "";

                // 1️⃣ Match thường / không dấu
                if (fullName.Contains(keyword) ||
                    name.Contains(keyword) ||
                    cccd.Contains(rawKeyword))
                    return true;

                // 2️⃣ Match viết tắt (QC, QN, NTM…)
                var fullInit = GetInitials(fullName);
                var nameInit = GetInitials(name);

                if (fullInit.StartsWith(keyword) ||
                    nameInit.StartsWith(keyword))
                    return true;

                return false;
            }).ToList();

            _totalPages = (int)Math.Ceiling(filtered.Count / (double)_pageSize);
            if (_totalPages == 0) _totalPages = 1;
            if (_currentPage > _totalPages) _currentPage = _totalPages;

            dgvTenants.DataSource = null;
            dgvTenants.DataSource = filtered
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            lblPage.Text = $"Trang {_currentPage}/{_totalPages}";
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            _currentPage = 1;
            ApplyFilterPaging();
        }

        // ================= PAGING =================
        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (_isLoading) return;
            if (_currentPage > 1)
            {
                _currentPage--;
                ApplyFilterPaging();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_isLoading) return;
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                ApplyFilterPaging();
            }
        }

        // ================= VALIDATE =================
        private bool ValidateInput()
        {
            if (!Regex.IsMatch(txtFullName.Text.Trim(), @"^[A-Za-zÀ-ỹ\s]{3,100}$"))
            {
                MessageBox.Show("Họ tên không hợp lệ");
                return false;
            }

            if (!Regex.IsMatch(txtName.Text.Trim(), @"^[A-Za-zÀ-ỹ\s]{2,50}$"))
            {
                MessageBox.Show("Tên gọi không hợp lệ");
                return false;
            }

            if (!Regex.IsMatch(txtCCCD.Text.Trim(), @"^\d{12}$"))
            {
                MessageBox.Show("CCCD phải đúng 12 chữ số");
                return false;
            }

            return true;
        }

        // ================= SAVE =================
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_isLoading || !ValidateInput()) return;

            _isLoading = true;
            btnSave.Enabled = false;

            try
            {
                if (_selectedId == 0)
                {
                    await _tenantService.CreateAsync(new Tenant
                    {
                        FullName = txtFullName.Text.Trim(),
                        Name = txtName.Text.Trim(),
                        CCCD = txtCCCD.Text.Trim()
                    });
                }
                else
                {
                    var tenant = await _tenantService.GetByIdAsync(_selectedId);
                    if (tenant == null) return;

                    tenant.FullName = txtFullName.Text.Trim();
                    tenant.Name = txtName.Text.Trim();
                    tenant.CCCD = txtCCCD.Text.Trim();

                    await _tenantService.UpdateAsync(tenant);
                }

                ClearForm();
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
                _isLoading = false;
            }
        }

        // ================= DELETE =================
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isLoading || _selectedId == 0) return;

            if (MessageBox.Show("Xóa khách này?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            _isLoading = true;
            btnDelete.Enabled = false;

            try
            {
                await _tenantService.DeleteAsync(_selectedId);
                ClearForm();
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }
            finally
            {
                btnDelete.Enabled = true;
                _isLoading = false;
            }
        }

        // ================= GRID CLICK =================
        private void dgvTenants_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoading || e.RowIndex < 0) return;

            var row = dgvTenants.Rows[e.RowIndex];
            _selectedId = (int)row.Cells["Id"].Value;

            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtName.Text = row.Cells["Name"].Value?.ToString();
            txtCCCD.Text = row.Cells["CCCD"].Value?.ToString();

            btnDelete.Enabled = true;
        }

        // ================= EXPORT CSV =================
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (_allTenants.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất");
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = "Tenants.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);
            sw.WriteLine("Id,FullName,Name,CCCD");

            foreach (var t in _allTenants)
            {
                sw.WriteLine($"{t.Id},\"{t.FullName}\",\"{t.Name}\",{t.CCCD}");
            }

            MessageBox.Show("Xuất CSV thành công!");
        }

        // ================= CLEAR =================
        private void ClearForm()
        {
            _selectedId = 0;
            txtFullName.Clear();
            txtName.Clear();
            txtCCCD.Clear();
            btnDelete.Enabled = false;
        }
    }
}
