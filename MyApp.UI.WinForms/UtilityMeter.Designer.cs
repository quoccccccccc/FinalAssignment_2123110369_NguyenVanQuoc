namespace MyApp.UI.WinForms.Forms
{
    partial class UtilityMeterForm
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
            gbGeneral = new GroupBox();
            lblRoom = new Label();
            cboRoom = new ComboBox();
            lblMonth = new Label();
            numMonth = new NumericUpDown();
            lblYear = new Label();
            numYear = new NumericUpDown();
            gbElectric = new GroupBox();
            lblElectricOld = new Label();
            txtElectricOld = new TextBox();
            lblElectricNew = new Label();
            txtElectricNew = new TextBox();
            lblElectricPrice = new Label();
            txtElectricPrice = new TextBox();
            lblElectricSubTotal = new Label();
            gbWater = new GroupBox();
            lblWaterOld = new Label();
            txtWaterOld = new TextBox();
            lblWaterNew = new Label();
            txtWaterNew = new TextBox();
            lblWaterPrice = new Label();
            txtWaterPrice = new TextBox();
            lblWaterSubTotal = new Label();
            btnAdd = new Button();
            dgvMeters = new DataGridView();
            lblHeader = new Label();
            lblTotalPreview = new Label();

            // --- CÁC CONTROL THÊM MỚI ---
            btnNext = new Button();
            btnPrev = new Button();
            lblPageInfo = new Label();
            btnExport = new Button();

            gbGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            gbElectric.SuspendLayout();
            gbWater.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMeters).BeginInit();
            SuspendLayout();

            // 
            // gbGeneral
            // 
            gbGeneral.Controls.Add(lblRoom);
            gbGeneral.Controls.Add(cboRoom);
            gbGeneral.Controls.Add(lblMonth);
            gbGeneral.Controls.Add(numMonth);
            gbGeneral.Controls.Add(lblYear);
            gbGeneral.Controls.Add(numYear);
            gbGeneral.Location = new Point(12, 60);
            gbGeneral.Name = "gbGeneral";
            gbGeneral.Size = new Size(360, 120);
            gbGeneral.TabIndex = 6;
            gbGeneral.TabStop = false;
            gbGeneral.Text = "Thông tin chung";

            // lblRoom
            lblRoom.Location = new Point(15, 30);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(65, 23);
            lblRoom.TabIndex = 0;
            lblRoom.Text = "Phòng:";

            // cboRoom
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Location = new Point(100, 27);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(245, 28);
            cboRoom.TabIndex = 1;

            // lblMonth
            lblMonth.Location = new Point(15, 75);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(65, 23);
            lblMonth.TabIndex = 2;
            lblMonth.Text = "Tháng:";

            // numMonth
            numMonth.Location = new Point(100, 73);
            numMonth.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numMonth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMonth.Name = "numMonth";
            numMonth.Size = new Size(70, 27);
            numMonth.TabIndex = 3;
            numMonth.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblYear
            lblYear.Location = new Point(185, 75);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(54, 23);
            lblYear.TabIndex = 4;
            lblYear.Text = "Năm:";

            // numYear
            numYear.Location = new Point(245, 73);
            numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(100, 27);
            numYear.TabIndex = 5;
            numYear.Value = new decimal(new int[] { 2026, 0, 0, 0 });

            // 
            // gbElectric
            // 
            gbElectric.BackColor = Color.Ivory;
            gbElectric.Controls.Add(lblElectricOld);
            gbElectric.Controls.Add(txtElectricOld);
            gbElectric.Controls.Add(lblElectricNew);
            gbElectric.Controls.Add(txtElectricNew);
            gbElectric.Controls.Add(lblElectricPrice);
            gbElectric.Controls.Add(txtElectricPrice);
            gbElectric.Controls.Add(lblElectricSubTotal);
            gbElectric.Location = new Point(12, 190);
            gbElectric.Name = "gbElectric";
            gbElectric.Size = new Size(360, 190);
            gbElectric.TabIndex = 5;
            gbElectric.TabStop = false;
            gbElectric.Text = "Chỉ số Điện (kWh)";

            // lblElectricOld
            lblElectricOld.Location = new Point(15, 30);
            lblElectricOld.Name = "lblElectricOld";
            lblElectricOld.Size = new Size(65, 23);
            lblElectricOld.TabIndex = 0;
            lblElectricOld.Text = "Số cũ:";

            // txtElectricOld
            txtElectricOld.BackColor = Color.FromArgb(230, 230, 230);
            txtElectricOld.Location = new Point(100, 27);
            txtElectricOld.Name = "txtElectricOld";
            txtElectricOld.ReadOnly = true;
            txtElectricOld.Size = new Size(245, 27);
            txtElectricOld.TabIndex = 1;

            // lblElectricNew
            lblElectricNew.Location = new Point(15, 70);
            lblElectricNew.Name = "lblElectricNew";
            lblElectricNew.Size = new Size(79, 23);
            lblElectricNew.TabIndex = 2;
            lblElectricNew.Text = "Số mới:";

            // txtElectricNew
            txtElectricNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtElectricNew.Location = new Point(100, 67);
            txtElectricNew.Name = "txtElectricNew";
            txtElectricNew.Size = new Size(245, 30);
            txtElectricNew.TabIndex = 3;

            // lblElectricPrice
            lblElectricPrice.Location = new Point(15, 110);
            lblElectricPrice.Name = "lblElectricPrice";
            lblElectricPrice.Size = new Size(79, 23);
            lblElectricPrice.TabIndex = 4;
            lblElectricPrice.Text = "Đơn giá:";

            // txtElectricPrice
            txtElectricPrice.Location = new Point(100, 107);
            txtElectricPrice.Name = "txtElectricPrice";
            txtElectricPrice.Size = new Size(245, 27);
            txtElectricPrice.TabIndex = 5;

            // lblElectricSubTotal
            lblElectricSubTotal.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblElectricSubTotal.ForeColor = Color.DarkGreen;
            lblElectricSubTotal.Location = new Point(100, 145);
            lblElectricSubTotal.Name = "lblElectricSubTotal";
            lblElectricSubTotal.Size = new Size(245, 25);
            lblElectricSubTotal.TabIndex = 6;
            lblElectricSubTotal.Text = "Thành tiền: 0 VNĐ";

            // 
            // gbWater
            // 
            gbWater.BackColor = Color.AliceBlue;
            gbWater.Controls.Add(lblWaterOld);
            gbWater.Controls.Add(txtWaterOld);
            gbWater.Controls.Add(lblWaterNew);
            gbWater.Controls.Add(txtWaterNew);
            gbWater.Controls.Add(lblWaterPrice);
            gbWater.Controls.Add(txtWaterPrice);
            gbWater.Controls.Add(lblWaterSubTotal);
            gbWater.Location = new Point(12, 390);
            gbWater.Name = "gbWater";
            gbWater.Size = new Size(360, 190);
            gbWater.TabIndex = 4;
            gbWater.TabStop = false;
            gbWater.Text = "Chỉ số Nước (m³)";

            // lblWaterOld
            lblWaterOld.Location = new Point(15, 30);
            lblWaterOld.Name = "lblWaterOld";
            lblWaterOld.Size = new Size(79, 23);
            lblWaterOld.TabIndex = 0;
            lblWaterOld.Text = "Số cũ:";

            // txtWaterOld
            txtWaterOld.BackColor = Color.FromArgb(230, 230, 230);
            txtWaterOld.Location = new Point(100, 27);
            txtWaterOld.Name = "txtWaterOld";
            txtWaterOld.ReadOnly = true;
            txtWaterOld.Size = new Size(245, 27);
            txtWaterOld.TabIndex = 1;

            // lblWaterNew
            lblWaterNew.Location = new Point(15, 70);
            lblWaterNew.Name = "lblWaterNew";
            lblWaterNew.Size = new Size(65, 23);
            lblWaterNew.TabIndex = 2;
            lblWaterNew.Text = "Số mới:";

            // txtWaterNew
            txtWaterNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtWaterNew.Location = new Point(100, 67);
            txtWaterNew.Name = "txtWaterNew";
            txtWaterNew.Size = new Size(245, 30);
            txtWaterNew.TabIndex = 3;

            // lblWaterPrice
            lblWaterPrice.Location = new Point(15, 110);
            lblWaterPrice.Name = "lblWaterPrice";
            lblWaterPrice.Size = new Size(79, 23);
            lblWaterPrice.TabIndex = 4;
            lblWaterPrice.Text = "Đơn giá:";

            // txtWaterPrice
            txtWaterPrice.Location = new Point(100, 107);
            txtWaterPrice.Name = "txtWaterPrice";
            txtWaterPrice.Size = new Size(245, 27);
            txtWaterPrice.TabIndex = 5;

            // lblWaterSubTotal
            lblWaterSubTotal.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblWaterSubTotal.ForeColor = Color.Blue;
            lblWaterSubTotal.Location = new Point(100, 145);
            lblWaterSubTotal.Name = "lblWaterSubTotal";
            lblWaterSubTotal.Size = new Size(245, 25);
            lblWaterSubTotal.TabIndex = 6;
            lblWaterSubTotal.Text = "Thành tiền: 0 VNĐ";

            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Orange;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(12, 630);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(360, 50);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "LƯU CHỈ SỐ";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            // 
            // dgvMeters
            // 
            dgvMeters.AllowUserToAddRows = false;
            dgvMeters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMeters.BackgroundColor = Color.White;
            dgvMeters.ColumnHeadersHeight = 29;
            dgvMeters.Location = new Point(390, 60);
            dgvMeters.Name = "dgvMeters";
            dgvMeters.ReadOnly = true;
            dgvMeters.RowHeadersVisible = false;
            dgvMeters.RowHeadersWidth = 51;
            dgvMeters.Size = new Size(840, 560); // Điều chỉnh lại chiều cao để đặt nút phân trang bên dưới
            dgvMeters.TabIndex = 1;

            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.DarkSlateBlue;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(411, 41);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "CHỈ SỐ ĐIỆN NƯỚC THÁNG";

            // 
            // lblTotalPreview
            // 
            lblTotalPreview.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalPreview.ForeColor = Color.Red;
            lblTotalPreview.Location = new Point(12, 590);
            lblTotalPreview.Name = "lblTotalPreview";
            lblTotalPreview.Size = new Size(360, 30);
            lblTotalPreview.TabIndex = 3;
            lblTotalPreview.Text = "TỔNG CỘNG: 0 VNĐ";
            lblTotalPreview.TextAlign = ContentAlignment.MiddleRight;

            // 
            // --- THIẾT LẬP CÁC CONTROL MỚI ---
            // 

            // btnPrev
            btnPrev.Location = new Point(390, 630);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(100, 35);
            btnPrev.TabIndex = 7;
            btnPrev.Text = "<< Trước";
            btnPrev.UseVisualStyleBackColor = true;

            // lblPageInfo
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(500, 637);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(100, 20);
            lblPageInfo.TabIndex = 8;
            lblPageInfo.Text = "Trang 1 / 1";

            // btnNext
            btnNext.Location = new Point(610, 630);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(100, 35);
            btnNext.TabIndex = 9;
            btnNext.Text = "Sau >>";
            btnNext.UseVisualStyleBackColor = true;

            // btnExport
            btnExport.BackColor = Color.SeaGreen;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(1080, 630);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(150, 35);
            btnExport.TabIndex = 10;
            btnExport.Text = "Xuất Excel (CSV)";
            btnExport.UseVisualStyleBackColor = false;

            // 
            // UtilityMeterForm
            // 
            ClientSize = new Size(1250, 700);
            Controls.Add(btnExport);
            Controls.Add(btnNext);
            Controls.Add(lblPageInfo);
            Controls.Add(btnPrev);
            Controls.Add(lblHeader);
            Controls.Add(dgvMeters);
            Controls.Add(btnAdd);
            Controls.Add(lblTotalPreview);
            Controls.Add(gbWater);
            Controls.Add(gbElectric);
            Controls.Add(gbGeneral);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "UtilityMeterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý chỉ số Điện Nước";

            gbGeneral.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            gbElectric.ResumeLayout(false);
            gbElectric.PerformLayout();
            gbWater.ResumeLayout(false);
            gbWater.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMeters).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbGeneral;
        private ComboBox cboRoom;
        private NumericUpDown numMonth;
        private NumericUpDown numYear;
        private GroupBox gbElectric;
        private TextBox txtElectricOld;
        private TextBox txtElectricNew;
        private TextBox txtElectricPrice;
        private Label lblElectricSubTotal;
        private GroupBox gbWater;
        private TextBox txtWaterOld;
        private TextBox txtWaterNew;
        private TextBox txtWaterPrice;
        private Label lblWaterSubTotal;
        private Button btnAdd;
        private DataGridView dgvMeters;
        private Label lblHeader;
        private Label lblRoom;
        private Label lblMonth;
        private Label lblYear;
        private Label lblElectricOld;
        private Label lblElectricNew;
        private Label lblElectricPrice;
        private Label lblWaterOld;
        private Label lblWaterNew;
        private Label lblWaterPrice;
        private Label lblTotalPreview;

        // Định nghĩa các control mới
        private Button btnNext;
        private Button btnPrev;
        private Label lblPageInfo;
        private Button btnExport;
    }
}