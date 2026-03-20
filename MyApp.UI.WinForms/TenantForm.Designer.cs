namespace MyApp.UI.WinForms.Forms
{
    partial class TenantForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblFullName;
        private Label lblName;
        private Label lblCCCD;

        private TextBox txtFullName;
        private TextBox txtName;
        private TextBox txtCCCD;

        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;

        private Label lblSearch;
        private TextBox txtSearch;

        private Button btnExportExcel;

        private DataGridView dgvTenants;

        private Button btnPrev;
        private Button btnNext;
        private Label lblPage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblFullName = new Label();
            lblName = new Label();
            lblCCCD = new Label();

            txtFullName = new TextBox();
            txtName = new TextBox();
            txtCCCD = new TextBox();

            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            lblSearch = new Label();
            txtSearch = new TextBox();

            btnExportExcel = new Button();

            dgvTenants = new DataGridView();

            btnPrev = new Button();
            btnNext = new Button();
            lblPage = new Label();

            ((System.ComponentModel.ISupportInitialize)(dgvTenants)).BeginInit();
            SuspendLayout();

            // ===== FORM =====
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Name = "TenantForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách thuê";

            // ===== LABELS =====
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(20, 22);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(70, 20);
            lblFullName.Text = "Họ và tên:";

            lblName.AutoSize = true;
            lblName.Location = new Point(20, 58);
            lblName.Name = "lblName";
            lblName.Size = new Size(62, 20);
            lblName.Text = "Tên gọi:";

            lblCCCD.AutoSize = true;
            lblCCCD.Location = new Point(20, 94);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Size = new Size(68, 20);
            lblCCCD.Text = "Số CCCD:";

            // ===== TEXTBOX INPUT =====
            txtFullName.Location = new Point(110, 19);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(320, 27);

            txtName.Location = new Point(110, 55);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 27);

            txtCCCD.Location = new Point(110, 91);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(320, 27);

            // ===== CRUD BUTTONS =====
            btnSave.Location = new Point(450, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 32);
            btnSave.Text = "Lưu (Thêm / Sửa)";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click; // ✅ KHÔNG await ở designer

            btnDelete.Location = new Point(450, 54);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(160, 32);
            btnDelete.Text = "Xóa";
            btnDelete.Enabled = false;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            btnClear.Location = new Point(450, 90);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 32);
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += (s, e) => ClearForm();

            // ===== SEARCH =====
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 140);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(73, 20);
            lblSearch.Text = "Tìm kiếm:";

            txtSearch.Location = new Point(110, 137);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(320, 27);
            txtSearch.PlaceholderText = "Nhập họ tên / tên gọi / CCCD...";

            // ===== EXPORT =====
            btnExportExcel.Location = new Point(450, 136);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(160, 32);
            btnExportExcel.Text = "Xuất Excel (CSV)";
            btnExportExcel.UseVisualStyleBackColor = true;
            // Click export đã gắn trong code-behind constructor (hoặc bạn có thể gắn ở đây)
            // btnExportExcel.Click += btnExportExcel_Click;

            // ===== DATAGRIDVIEW =====
            dgvTenants.Location = new Point(20, 180);
            dgvTenants.Name = "dgvTenants";
            dgvTenants.Size = new Size(860, 320);
            dgvTenants.ReadOnly = true;
            dgvTenants.AllowUserToAddRows = false;
            dgvTenants.AllowUserToDeleteRows = false;
            dgvTenants.RowHeadersVisible = false;
            dgvTenants.MultiSelect = false;
            dgvTenants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTenants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTenants.AutoGenerateColumns = false;

            dgvTenants.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                Visible = false
            });

            dgvTenants.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                DataPropertyName = "FullName",
                HeaderText = "Họ và tên"
            });

            dgvTenants.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                DataPropertyName = "Name",
                HeaderText = "Tên gọi"
            });

            dgvTenants.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CCCD",
                DataPropertyName = "CCCD",
                HeaderText = "CCCD"
            });

            dgvTenants.CellClick += dgvTenants_CellClick;

            // ===== PAGING =====
            btnPrev.Location = new Point(20, 515);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(110, 32);
            btnPrev.Text = "« Trước";
            btnPrev.UseVisualStyleBackColor = true;

            btnNext.Location = new Point(140, 515);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(110, 32);
            btnNext.Text = "Sau »";
            btnNext.UseVisualStyleBackColor = true;

            lblPage.AutoSize = true;
            lblPage.Location = new Point(270, 521);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(78, 20);
            lblPage.Text = "Trang 1/1";

            // ===== ADD CONTROLS =====
            Controls.Add(lblFullName);
            Controls.Add(lblName);
            Controls.Add(lblCCCD);

            Controls.Add(txtFullName);
            Controls.Add(txtName);
            Controls.Add(txtCCCD);

            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);

            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnExportExcel);

            Controls.Add(dgvTenants);

            Controls.Add(btnPrev);
            Controls.Add(btnNext);
            Controls.Add(lblPage);

            ((System.ComponentModel.ISupportInitialize)(dgvTenants)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
