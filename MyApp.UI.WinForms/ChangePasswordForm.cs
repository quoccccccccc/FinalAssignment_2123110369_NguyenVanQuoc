using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;

namespace MyApp.UI.WinForms.Forms
{
    public partial class ChangePasswordForm : Form
    {
        private readonly IAuthService _authService;
        private User? _currentUser;

        // ✅ CHỈ INJECT SERVICE
        public ChangePasswordForm(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        // ✅ TRUYỀN USER SAU (KHÔNG QUA DI)
        public void SetUser(User user)
        {
            _currentUser = user;
        }

        // ✅ async Task – AN TOÀN EF CORE
        private async Task btnSave_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Không xác định được người dùng");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOld.Text) ||
                string.IsNullOrWhiteSpace(txtNew.Text) ||
                string.IsNullOrWhiteSpace(txtConfirm.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("Mật khẩu mới không khớp");
                return;
            }

            btnSave.Enabled = false; // chống click nhanh gây double query

            try
            {
                var ok = await _authService.ChangePasswordAsync(
                    _currentUser.Id,
                    txtOld.Text,
                    txtNew.Text
                );

                if (!ok)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng");
                    return;
                }

                MessageBox.Show("Đổi mật khẩu thành công");
                Close();
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}
