namespace MyApp.UI.WinForms.Forms
{
    partial class InvoiceForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            gbFees = new GroupBox();
            lblTotal = new Label();
            txtTotal = new TextBox();
            chkPaid = new CheckBox();
            lblWaterFee = new Label();
            txtWaterFee = new TextBox();
            lblElectricFee = new Label();
            txtElectricFee = new TextBox();
            lblRoomFee = new Label();
            txtRoomFee = new TextBox();
            gbGeneral = new GroupBox();
            lblUtility = new Label();
            cboUtilityMeter = new ComboBox();
            lblContract = new Label();
            cboContract = new ComboBox();
            numYear = new NumericUpDown();
            lblYear = new Label();
            numMonth = new NumericUpDown();
            lblMonth = new Label();
            btnAdd = new Button();
            dgvInvoices = new DataGridView();
            lblHeader = new Label();
            pnlLeft.SuspendLayout();
            gbFees.SuspendLayout();
            gbGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            SuspendLayout();

            // pnlLeft
            pnlLeft.BackColor = Color.FromArgb(245, 245, 250);
            pnlLeft.Controls.Add(gbFees);
            pnlLeft.Controls.Add(gbGeneral);
            pnlLeft.Controls.Add(btnAdd);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 60);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(380, 661);
            pnlLeft.TabIndex = 0;

            // gbGeneral
            gbGeneral.Controls.Add(lblUtility);
            gbGeneral.Controls.Add(cboUtilityMeter);
            gbGeneral.Controls.Add(lblContract);
            gbGeneral.Controls.Add(cboContract);
            gbGeneral.Controls.Add(numYear);
            gbGeneral.Controls.Add(lblYear);
            gbGeneral.Controls.Add(numMonth);
            gbGeneral.Controls.Add(lblMonth);
            gbGeneral.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbGeneral.Location = new Point(12, 12);
            gbGeneral.Name = "gbGeneral";
            gbGeneral.Size = new Size(350, 220);
            gbGeneral.TabIndex = 0;
            gbGeneral.Text = "THÔNG TIN CHUNG";

            lblContract.Text = "Hợp đồng (Phòng):";
            lblContract.Location = new Point(15, 30);
            cboContract.Location = new Point(15, 55);
            cboContract.Size = new Size(320, 28);
            cboContract.DropDownStyle = ComboBoxStyle.DropDownList;

            lblUtility.Text = "Chỉ số điện nước:";
            lblUtility.Location = new Point(15, 95);
            cboUtilityMeter.Location = new Point(15, 120);
            cboUtilityMeter.Size = new Size(320, 28);
            cboUtilityMeter.DropDownStyle = ComboBoxStyle.DropDownList;

            lblMonth.Text = "Tháng:";
            lblMonth.Location = new Point(15, 165);
            numMonth.Location = new Point(70, 163);
            numMonth.Size = new Size(70, 27);

            lblYear.Text = "Năm:";
            lblYear.Location = new Point(170, 165);
            numYear.Location = new Point(220, 163);
            numYear.Size = new Size(115, 27);
            numYear.Maximum = 2100;
            numYear.Value = 2026;

            // gbFees
            gbFees.Controls.Add(lblTotal);
            gbFees.Controls.Add(txtTotal);
            gbFees.Controls.Add(chkPaid);
            gbFees.Controls.Add(lblWaterFee);
            gbFees.Controls.Add(txtWaterFee);
            gbFees.Controls.Add(lblElectricFee);
            gbFees.Controls.Add(txtElectricFee);
            gbFees.Controls.Add(lblRoomFee);
            gbFees.Controls.Add(txtRoomFee);
            gbFees.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbFees.Location = new Point(12, 240);
            gbFees.Name = "gbFees";
            gbFees.Size = new Size(350, 310);
            gbFees.TabIndex = 1;
            gbFees.Text = "CHI TIẾT THANH TOÁN";

            lblRoomFee.Text = "Tiền phòng:";
            lblRoomFee.Location = new Point(15, 35);
            txtRoomFee.Location = new Point(130, 32);
            txtRoomFee.Size = new Size(205, 27);

            lblElectricFee.Text = "Tiền điện:";
            lblElectricFee.Location = new Point(15, 80);
            txtElectricFee.Location = new Point(130, 77);
            txtElectricFee.Size = new Size(205, 27);

            lblWaterFee.Text = "Tiền nước:";
            lblWaterFee.Location = new Point(15, 125);
            txtWaterFee.Location = new Point(130, 122);
            txtWaterFee.Size = new Size(205, 27);

            lblTotal.Text = "TỔNG CỘNG:";
            lblTotal.ForeColor = Color.DarkRed;
            lblTotal.Location = new Point(15, 180);
            txtTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtTotal.ForeColor = Color.Red;
            txtTotal.Location = new Point(15, 205);
            txtTotal.Size = new Size(320, 34);
            txtTotal.TextAlign = HorizontalAlignment.Right;

            chkPaid.Text = "Đã thanh toán";
            chkPaid.Location = new Point(15, 260);
            chkPaid.ForeColor = Color.Green;

            // btnAdd - ĐĂNG KÝ SỰ KIỆN CLICK Ở ĐÂY
            btnAdd.BackColor = Color.FromArgb(0, 120, 215);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(12, 570);
            btnAdd.Size = new Size(350, 50);
            btnAdd.Text = "TẠO HÓA ĐƠN MỚI";
            btnAdd.Click += new EventHandler(btnAdd_Click); // QUAN TRỌNG NHẤT

            // dgvInvoices
            dgvInvoices.BackgroundColor = Color.White;
            dgvInvoices.BorderStyle = BorderStyle.None;
            dgvInvoices.Dock = DockStyle.Fill;
            dgvInvoices.Location = new Point(380, 60);
            dgvInvoices.Name = "dgvInvoices";
            dgvInvoices.RowHeadersVisible = false;
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.Size = new Size(802, 661);

            // lblHeader
            lblHeader.BackColor = Color.FromArgb(60, 80, 120);
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(0, 0);
            lblHeader.Size = new Size(1182, 60);
            lblHeader.Text = "QUẢN LÝ HÓA ĐƠN DỊCH VỤ";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Padding = new Padding(15, 0, 0, 0);

            // InvoiceForm
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 721);
            Controls.Add(dgvInvoices);
            Controls.Add(pnlLeft);
            Controls.Add(lblHeader);
            Name = "InvoiceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Hóa đơn";
            pnlLeft.ResumeLayout(false);
            gbFees.ResumeLayout(false);
            gbFees.PerformLayout();
            gbGeneral.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private GroupBox gbGeneral;
        private GroupBox gbFees;
        private Label lblContract;
        private ComboBox cboContract;
        private Label lblUtility;
        private ComboBox cboUtilityMeter;
        private NumericUpDown numYear;
        private Label lblYear;
        private NumericUpDown numMonth;
        private Label lblMonth;
        private Label lblRoomFee;
        private TextBox txtRoomFee;
        private Label lblElectricFee;
        private TextBox txtElectricFee;
        private Label lblWaterFee;
        private TextBox txtWaterFee;
        private Label lblTotal;
        private TextBox txtTotal;
        private CheckBox chkPaid;
        private Button btnAdd;
        private DataGridView dgvInvoices;
        private Label lblHeader;
    }
}