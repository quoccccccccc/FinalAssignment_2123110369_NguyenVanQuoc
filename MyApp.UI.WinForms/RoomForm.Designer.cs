namespace MyApp.UI.WinForms.Forms
{
    partial class RoomForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvRooms = new DataGridView();
            gbInput = new GroupBox();
            lblStatus = new Label();
            lblPrice = new Label();
            lblRoomCode = new Label();
            cboStatus = new ComboBox();
            txtPrice = new TextBox();
            txtRoomCode = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            // ===== PAGING =====
            btnPrev = new Button();
            btnNext = new Button();
            lblPage = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            gbInput.SuspendLayout();
            SuspendLayout();

            // ===== DATAGRIDVIEW =====
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.Location = new Point(340, 12);
            dgvRooms.MultiSelect = false;
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(530, 390);
            dgvRooms.CellClick += dgvRooms_CellClick;

            dgvRooms.AutoGenerateColumns = false;

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                Visible = false
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RoomCode",
                DataPropertyName = "RoomCode",
                HeaderText = "Mã Phòng"
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                DataPropertyName = "Price",
                HeaderText = "Giá Phòng"
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                DataPropertyName = "Status",
                HeaderText = "Trạng Thái"
            });

            // ===== GROUPBOX =====
            gbInput.Text = "Thông Tin Phòng";
            gbInput.Location = new Point(12, 12);
            gbInput.Size = new Size(310, 180);
            gbInput.Controls.AddRange(new Control[]
            {
                lblRoomCode, txtRoomCode,
                lblPrice, txtPrice,
                lblStatus, cboStatus
            });

            lblRoomCode.Text = "Mã Phòng:";
            lblRoomCode.Location = new Point(15, 35);

            lblPrice.Text = "Giá Phòng:";
            lblPrice.Location = new Point(15, 80);

            lblStatus.Text = "Trạng Thái:";
            lblStatus.Location = new Point(15, 125);

            txtRoomCode.Location = new Point(120, 32);
            txtRoomCode.Size = new Size(170, 27);

            txtPrice.Location = new Point(120, 77);
            txtPrice.Size = new Size(170, 27);

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Location = new Point(120, 122);
            cboStatus.Size = new Size(170, 28);

            // ===== BUTTONS =====
            btnAdd.Text = "➕ Thêm";
            btnAdd.Location = new Point(12, 210);
            btnAdd.Size = new Size(145, 45);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "📝 Cập Nhật";
            btnUpdate.Location = new Point(177, 210);
            btnUpdate.Size = new Size(145, 45);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "🗑️ Xóa";
            btnDelete.Location = new Point(12, 270);
            btnDelete.Size = new Size(145, 45);
            btnDelete.Click += btnDelete_Click;

            btnClear.Text = "🔄 Làm Mới";
            btnClear.Location = new Point(177, 270);
            btnClear.Size = new Size(145, 45);
            btnClear.Click += (s, e) => ClearForm();

            // ===== PAGING CONTROLS =====
            btnPrev.Text = "<<";
            btnPrev.Location = new Point(340, 410);
            btnPrev.Size = new Size(60, 30);

            lblPage.Text = "Trang 1 / 1";
            lblPage.Location = new Point(410, 415);
            lblPage.Size = new Size(120, 23);
            lblPage.TextAlign = ContentAlignment.MiddleCenter;

            btnNext.Text = ">>";
            btnNext.Location = new Point(540, 410);
            btnNext.Size = new Size(60, 30);

            // ===== FORM =====
            ClientSize = new Size(882, 453);
            Controls.AddRange(new Control[]
            {
                dgvRooms, gbInput,
                btnAdd, btnUpdate, btnDelete, btnClear,
                btnPrev, lblPage, btnNext
            });
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Text = "Hệ Thống Quản Lý Phòng";

            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            gbInput.ResumeLayout(false);
            gbInput.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridView dgvRooms;
        private GroupBox gbInput;
        private TextBox txtRoomCode;
        private TextBox txtPrice;
        private ComboBox cboStatus;
        private Label lblRoomCode;
        private Label lblPrice;
        private Label lblStatus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // ===== PAGING =====
        private Button btnPrev;
        private Button btnNext;
        private Label lblPage;
    }
}
