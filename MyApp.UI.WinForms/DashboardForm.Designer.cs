namespace MyApp.UI.WinForms.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel table;
        private Label lblTotalRooms;
        private Label lblRentedRooms;
        private Label lblEmptyRooms;
        private Label lblActiveContracts;
        private Label lblRevenue;
        private Label lblUnpaidInvoices;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.table = new TableLayoutPanel();

            this.lblTotalRooms = CreateValueLabel();
            this.lblRentedRooms = CreateValueLabel();
            this.lblEmptyRooms = CreateValueLabel();
            this.lblActiveContracts = CreateValueLabel();
            this.lblRevenue = CreateValueLabel();
            this.lblUnpaidInvoices = CreateValueLabel();

            // ===== TABLE =====
            this.table.ColumnCount = 3;
            this.table.RowCount = 2;
            this.table.Dock = DockStyle.Fill;
            this.table.Padding = new Padding(20);

            for (int i = 0; i < 3; i++)
                this.table.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 33.33F));

            this.table.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));
            this.table.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));

            // ===== ADD CARDS =====
            this.table.Controls.Add(CreateCard("TỔNG PHÒNG", lblTotalRooms), 0, 0);
            this.table.Controls.Add(CreateCard("PHÒNG ĐANG THUÊ", lblRentedRooms), 1, 0);
            this.table.Controls.Add(CreateCard("PHÒNG TRỐNG", lblEmptyRooms), 2, 0);

            this.table.Controls.Add(CreateCard("HỢP ĐỒNG HIỆU LỰC", lblActiveContracts), 0, 1);
            this.table.Controls.Add(CreateCard("DOANH THU THÁNG", lblRevenue), 1, 1);
            this.table.Controls.Add(CreateCard("HÓA ĐƠN CHƯA THANH TOÁN", lblUnpaidInvoices), 2, 1);

            // ===== FORM =====
            this.Controls.Add(this.table);
            this.Text = "Dashboard";
            this.ClientSize = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += new EventHandler(this.DashboardForm_Load);
        }

        // ===== HELPER =====
        private Label CreateValueLabel()
        {
            return new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 45)
            };
        }

        private Panel CreateCard(string title, Label value)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(10)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(20, 15),
                AutoSize = true
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(value);
            return panel;
        }
    }
}
