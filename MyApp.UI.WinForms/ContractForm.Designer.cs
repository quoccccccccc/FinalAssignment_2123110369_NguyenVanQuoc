namespace MyApp.UI.WinForms.Forms
{
    partial class ContractForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private GroupBox gbContractInfo;
        private ComboBox cboRoom;
        private ComboBox cboTenant;
        private ComboBox cboStatus;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private TextBox txtDeposit;
        private Button btnAdd;
        private Button btnEndContract;

        private DataGridView dgvContracts;

        // ===== PAGING CONTROLS =====
        private Button btnPrev;
        private Button btnNext;
        private Label lblPage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblTitle = new Label();
            gbContractInfo = new GroupBox();
            cboRoom = new ComboBox();
            cboTenant = new ComboBox();
            cboStatus = new ComboBox();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            txtDeposit = new TextBox();
            btnAdd = new Button();
            btnEndContract = new Button();

            dgvContracts = new DataGridView();

            btnPrev = new Button();
            btnNext = new Button();
            lblPage = new Label();

            SuspendLayout();

            // ================= TITLE =================
            lblTitle.Text = "QUẢN LÝ HỢP ĐỒNG";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Size = new Size(350, 40);

            // ================= GROUP BOX =================
            gbContractInfo.Text = "Thông tin hợp đồng";
            gbContractInfo.Location = new Point(12, 60);
            gbContractInfo.Size = new Size(350, 310);

            // ================= CONTROLS =================
            cboRoom.Location = new Point(130, 30);
            cboRoom.Size = new Size(190, 23);

            cboTenant.Location = new Point(130, 70);
            cboTenant.Size = new Size(190, 23);

            dtpStartDate.Location = new Point(130, 110);
            dtpStartDate.Size = new Size(190, 23);

            dtpEndDate.Location = new Point(130, 150);
            dtpEndDate.Size = new Size(190, 23);

            txtDeposit.Location = new Point(130, 190);
            txtDeposit.Size = new Size(190, 23);

            cboStatus.Location = new Point(130, 230);
            cboStatus.Size = new Size(190, 23);

            gbContractInfo.Controls.AddRange(new Control[]
            {
                new Label(){ Text="Phòng:", Location=new Point(15,30), AutoSize=true },
                cboRoom,

                new Label(){ Text="Người thuê:", Location=new Point(15,70), AutoSize=true },
                cboTenant,

                new Label(){ Text="Bắt đầu:", Location=new Point(15,110), AutoSize=true },
                dtpStartDate,

                new Label(){ Text="Kết thúc:", Location=new Point(15,150), AutoSize=true },
                dtpEndDate,

                new Label(){ Text="Tiền cọc:", Location=new Point(15,190), AutoSize=true },
                txtDeposit,

                new Label(){ Text="Trạng thái:", Location=new Point(15,230), AutoSize=true },
                cboStatus
            });

            // ================= BUTTON ADD =================
            btnAdd.Text = "TẠO HỢP ĐỒNG";
            btnAdd.Location = new Point(12, 385);
            btnAdd.Size = new Size(170, 45);
            btnAdd.Click += btnAdd_Click;

            // ================= BUTTON END =================
            btnEndContract.Text = "KẾT THÚC";
            btnEndContract.Location = new Point(192, 385);
            btnEndContract.Size = new Size(170, 45);
            btnEndContract.Click += btnEndContract_Click;

            // ================= DATAGRIDVIEW =================
            dgvContracts.Location = new Point(380, 60);
            dgvContracts.Size = new Size(500, 330);
            dgvContracts.ReadOnly = true;
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.AllowUserToDeleteRows = false;
            dgvContracts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContracts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContracts.CellDoubleClick += dgvContracts_CellDoubleClick;

            // ================= PAGING =================
            btnPrev.Text = "<<";
            btnPrev.Location = new Point(380, 400);
            btnPrev.Size = new Size(60, 30);

            lblPage.Text = "Trang 1 / 1";
            lblPage.Location = new Point(450, 405);
            lblPage.Size = new Size(120, 23);
            lblPage.TextAlign = ContentAlignment.MiddleCenter;

            btnNext.Text = ">>";
            btnNext.Location = new Point(580, 400);
            btnNext.Size = new Size(60, 30);

            // ================= FORM =================
            ClientSize = new Size(900, 450);
            Controls.Add(lblTitle);
            Controls.Add(gbContractInfo);
            Controls.Add(btnAdd);
            Controls.Add(btnEndContract);
            Controls.Add(dgvContracts);
            Controls.Add(btnPrev);
            Controls.Add(lblPage);
            Controls.Add(btnNext);

            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý hợp đồng";

            ResumeLayout(false);
        }
    }
}
