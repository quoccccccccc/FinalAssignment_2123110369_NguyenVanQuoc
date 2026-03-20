using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;
using MyApp.Domain.Enums;
using System.Text.RegularExpressions;

namespace MyApp.UI.WinForms.Forms
{
    public partial class RoomForm : Form
    {
        private readonly IRoomService _roomService;
        private int _selectedId = 0;

        // ===== PAGING =====
        private List<Room> _allRooms = new();
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalPages = 1;

        public RoomForm()
        {
            InitializeComponent();

            _roomService = Program.ServiceProvider.GetRequiredService<IRoomService>();

            LoadStatus();
            LoadData();

            btnPrev.Click += btnPrev_Click;
            btnNext.Click += btnNext_Click;
        }

        // ================= LOAD =================
        private void LoadStatus()
        {
            cboStatus.DataSource = Enum.GetValues(typeof(RoomStatus));
        }

        private async void LoadData()
        {
            _allRooms = await _roomService.GetAllAsync();

            _totalPages = (int)Math.Ceiling(
                (double)_allRooms.Count / _pageSize);

            _currentPage = 1;
            LoadPage();
        }

        private void LoadPage()
        {
            var pageData = _allRooms
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            dgvRooms.DataSource = pageData;

            lblPage.Text = $"Trang {_currentPage} / {_totalPages}";
        }

        // ================= PAGING =================
        private void btnPrev_Click(object? sender, EventArgs e)
        {
            if (_currentPage <= 1) return;
            _currentPage--;
            LoadPage();
        }

        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (_currentPage >= _totalPages) return;
            _currentPage++;
            LoadPage();
        }

        // ================= VALIDATE =================
        private async Task<bool> ValidateRoomAsync()
        {
            var roomCode = txtRoomCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(roomCode))
            {
                MessageBox.Show("Mã phòng không được để trống");
                txtRoomCode.Focus();
                return false;
            }

            if (roomCode.Length < 2 || roomCode.Length > 10)
            {
                MessageBox.Show("Mã phòng phải từ 2 đến 10 ký tự");
                txtRoomCode.Focus();
                return false;
            }

            if (!Regex.IsMatch(roomCode, @"^[A-Za-z0-9]+$"))
            {
                MessageBox.Show("Mã phòng chỉ được chứa chữ và số (VD: A01, P102)");
                txtRoomCode.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out var price))
            {
                MessageBox.Show("Giá phòng phải là số");
                txtPrice.Focus();
                return false;
            }

            if (price <= 0)
            {
                MessageBox.Show("Giá phòng phải lớn hơn 0");
                txtPrice.Focus();
                return false;
            }

            var rooms = await _roomService.GetAllAsync();

            bool isDuplicate = rooms.Any(r =>
                r.RoomCode.Equals(roomCode, StringComparison.OrdinalIgnoreCase)
                && r.Id != _selectedId);

            if (isDuplicate)
            {
                MessageBox.Show("Mã phòng đã tồn tại");
                txtRoomCode.Focus();
                return false;
            }

            return true;
        }

        // ================= ADD =================
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!await ValidateRoomAsync()) return;

            var room = new Room
            {
                RoomCode = txtRoomCode.Text.Trim(),
                Price = decimal.Parse(txtPrice.Text.Trim()),
                Status = (RoomStatus)cboStatus.SelectedItem
            };

            await _roomService.CreateAsync(room);
            LoadData();
            MessageBox.Show("Thêm phòng thành công");
            ClearForm();
        }

        // ================= UPDATE =================
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần sửa");
                return;
            }

            if (!await ValidateRoomAsync()) return;

            var room = await _roomService.GetByIdAsync(_selectedId);
            if (room == null) return;

            room.RoomCode = txtRoomCode.Text.Trim();
            room.Price = decimal.Parse(txtPrice.Text.Trim());
            room.Status = (RoomStatus)cboStatus.SelectedItem;

            await _roomService.UpdateAsync(room);
            LoadData();
            MessageBox.Show("Cập nhật thành công");
            ClearForm();
        }

        // ================= DELETE =================
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa");
                return;
            }

            if (MessageBox.Show(
                "Bạn có chắc muốn xóa phòng này?",
                "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            await _roomService.DeleteAsync(_selectedId);
            LoadData();
            MessageBox.Show("Đã xóa phòng");
            ClearForm();
        }

        // ================= GRID CLICK =================
        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRooms.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtRoomCode.Text = row.Cells["RoomCode"].Value?.ToString();
            txtPrice.Text = row.Cells["Price"].Value?.ToString();
            cboStatus.SelectedItem = (RoomStatus)row.Cells["Status"].Value;
        }

        // ================= CLEAR =================
        private void ClearForm()
        {
            _selectedId = 0;
            txtRoomCode.Clear();
            txtPrice.Clear();
            cboStatus.SelectedIndex = 0;
        }
    }
}
