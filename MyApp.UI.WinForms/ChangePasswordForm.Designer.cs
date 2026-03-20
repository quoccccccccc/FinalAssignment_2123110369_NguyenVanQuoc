namespace MyApp.UI.WinForms.Forms
{
    partial class ChangePasswordForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtOld;
        private TextBox txtNew;
        private TextBox txtConfirm;
        private Button btnSave;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtOld = new TextBox();
            txtNew = new TextBox();
            txtConfirm = new TextBox();
            btnSave = new Button();
            lblTitle = new Label();

            SuspendLayout();

            // ===== TITLE =====
            lblTitle.Text = "ĐỔI MẬT KHẨU";
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(40, 15);
            lblTitle.Size = new Size(250, 30);

            // ===== OLD PASSWORD =====
            txtOld.PlaceholderText = "Mật khẩu cũ";
            txtOld.Location = new Point(40, 60);
            txtOld.Size = new Size(220, 27);
            txtOld.UseSystemPasswordChar = true;

            // ===== NEW PASSWORD =====
            txtNew.PlaceholderText = "Mật khẩu mới";
            txtNew.Location = new Point(40, 100);
            txtNew.Size = new Size(220, 27);
            txtNew.UseSystemPasswordChar = true;

            // ===== CONFIRM PASSWORD =====
            txtConfirm.PlaceholderText = "Nhập lại mật khẩu mới";
            txtConfirm.Location = new Point(40, 140);
            txtConfirm.Size = new Size(220, 27);
            txtConfirm.UseSystemPasswordChar = true;

            // ===== BUTTON SAVE =====
            btnSave.Text = "Đổi mật khẩu";
            btnSave.Location = new Point(40, 185);
            btnSave.Size = new Size(220, 40);

            // ⚠️ QUAN TRỌNG: gắn event async Task bằng lambda
            btnSave.Click += async (s, e) => await btnSave_Click(s, e);

            // ===== FORM =====
            ClientSize = new Size(300, 250);
            Controls.Add(lblTitle);
            Controls.Add(txtOld);
            Controls.Add(txtNew);
            Controls.Add(txtConfirm);
            Controls.Add(btnSave);

            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi mật khẩu";

            ResumeLayout(false);
        }
    }
}
