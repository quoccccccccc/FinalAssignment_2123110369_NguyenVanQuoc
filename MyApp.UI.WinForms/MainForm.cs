using Microsoft.Extensions.DependencyInjection;
using MyApp.Domain.Entities;
using MyApp.Domain.Enums;
using MyApp.Domain.Enums.MyApp.Domain.Enums;

namespace MyApp.UI.WinForms.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            ApplyAuthorization();
        }

        // ================= PHÂN QUYỀN =================
        private void ApplyAuthorization()
        {
            lblUser.Text = $"Xin chào: {_currentUser.Username}";

            // User (Staff / Quản lý nghiệp vụ)
            if (_currentUser.Role.Name == UserRole.Staff)
            {
                // ❌ KHÔNG được phép
                menuUser.Visible = false;        // Quản lý user
                menuDashboard.Visible = false;  // Dashboard
                menuInvoice.Visible = false;    // Hóa đơn ❌

                // ✅ ĐƯỢC phép
                menuRoom.Visible = true;
                menuTenant.Visible = true;
                menuContract.Visible = true;
                menuUtilityMeter.Visible = true;
            }

            // Admin → toàn quyền, không cần xử lý
        }

        // ================= MENU =================
        private void menuDashboard_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider
                .GetRequiredService<DashboardForm>()
                .ShowDialog();
        }

        private void menuRoom_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider
                .GetRequiredService<RoomForm>()
                .ShowDialog();
        }

        private void menuTenant_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider
                .GetRequiredService<TenantForm>()
                .ShowDialog();
        }

        private void menuContract_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider
                .GetRequiredService<ContractForm>()
                .ShowDialog();
        }

        private void menuInvoice_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider
                .GetRequiredService<InvoiceForm>()
                .ShowDialog();
        }

        private void menuUtilityMeter_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider
                .GetRequiredService<UtilityMeterForm>()
                .ShowDialog();
        }

        // ================= ĐỔI MẬT KHẨU =================
        private void menuChangePassword_Click(object sender, EventArgs e)
        {
            var form = Program.ServiceProvider
                .GetRequiredService<ChangePasswordForm>();

            form.SetUser(_currentUser);
            form.ShowDialog();
        }

        // ================= ĐĂNG XUẤT =================
        private void menuLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Hide();

            using var scope = Program.ServiceProvider.CreateScope();
            var loginForm = scope.ServiceProvider.GetRequiredService<LoginForm>();
            loginForm.ShowDialog();

            Close();
        }
    }
}
