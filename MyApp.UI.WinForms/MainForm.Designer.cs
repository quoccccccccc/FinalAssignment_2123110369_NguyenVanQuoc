namespace MyApp.UI.WinForms.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem menuDashboard;
        private ToolStripMenuItem menuRoom;
        private ToolStripMenuItem menuTenant;
        private ToolStripMenuItem menuContract;
        private ToolStripMenuItem menuInvoice;
        private ToolStripMenuItem menuUtilityMeter;

        private ToolStripMenuItem menuUser;
        private ToolStripMenuItem menuChangePassword; // ⭐ THÊM
        private ToolStripMenuItem menuLogout;

        private Label lblUser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.menuStrip = new MenuStrip();

            this.menuDashboard = new ToolStripMenuItem();
            this.menuRoom = new ToolStripMenuItem();
            this.menuTenant = new ToolStripMenuItem();
            this.menuContract = new ToolStripMenuItem();
            this.menuInvoice = new ToolStripMenuItem();
            this.menuUtilityMeter = new ToolStripMenuItem();

            this.menuUser = new ToolStripMenuItem();
            this.menuChangePassword = new ToolStripMenuItem(); // ⭐
            this.menuLogout = new ToolStripMenuItem();

            this.lblUser = new Label();

            // ===== MENU STRIP =====
            this.menuStrip.Items.AddRange(new ToolStripItem[]
            {
                this.menuDashboard,
                this.menuRoom,
                this.menuTenant,
                this.menuContract,
                this.menuInvoice,
                this.menuUtilityMeter,
                this.menuUser,
                this.menuLogout
            });

            this.menuStrip.Dock = DockStyle.Top;

            // ===== MENU DASHBOARD =====
            this.menuDashboard.Text = "Dashboard";
            this.menuDashboard.Click += menuDashboard_Click;

            // ===== MENU ROOM =====
            this.menuRoom.Text = "Quản lý phòng";
            this.menuRoom.Click += menuRoom_Click;

            // ===== MENU TENANT =====
            this.menuTenant.Text = "Khách thuê";
            this.menuTenant.Click += menuTenant_Click;

            // ===== MENU CONTRACT =====
            this.menuContract.Text = "Hợp đồng";
            this.menuContract.Click += menuContract_Click;

            // ===== MENU INVOICE =====
            this.menuInvoice.Text = "Hóa đơn";
            this.menuInvoice.Click += menuInvoice_Click;

            // ===== MENU UTILITY =====
            this.menuUtilityMeter.Text = "Điện / Nước";
            this.menuUtilityMeter.Click += menuUtilityMeter_Click;

            // ===== MENU USER =====
            this.menuUser.Text = "Người dùng";

            // ⭐⭐ MENU CON: ĐỔI MẬT KHẨU ⭐⭐
            this.menuChangePassword.Text = "Đổi mật khẩu";
            this.menuChangePassword.Click += menuChangePassword_Click;
            this.menuUser.DropDownItems.Add(this.menuChangePassword);

            // ===== MENU LOGOUT =====
            this.menuLogout.Text = "Đăng xuất";
            this.menuLogout.Click += menuLogout_Click;

            // ===== LABEL USER =====
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblUser.Location = new Point(10, 35);
            this.lblUser.Text = "Xin chào:";

            // ===== FORM =====
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.lblUser);

            this.MainMenuStrip = this.menuStrip;
            this.Text = "Hệ thống quản lý phòng trọ";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
