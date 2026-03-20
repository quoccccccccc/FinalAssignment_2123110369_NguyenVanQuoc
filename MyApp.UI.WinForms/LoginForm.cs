using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;

namespace MyApp.UI.WinForms.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;

        public LoginForm(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        // ================= VALIDATE =================
        private bool ValidateLoginInput()
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập");
                txtUsername.Focus();
                return false;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Tên đăng nhập phải ít nhất 3 ký tự");
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu");
                txtPassword.Focus();
                return false;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Mật khẩu phải ít nhất 4 ký tự");
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        // ================= LOGIN =================
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateLoginInput()) return;

            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text.Trim();

            var user = await _authService.LoginAsync(username, password);

            if (user == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Mở MainForm + truyền user
            Hide();
            var main = new MainForm(user);
            main.ShowDialog();
            Close();
        }
    }
}
