using Microsoft.Extensions.DependencyInjection;
using MyApp.Domain.Enums;
using MyApp.Infrastructure.Services;

namespace MyApp.UI.WinForms.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly DashboardService _service;

        // ⚠️ KHÔNG ĐƯỢC new DashboardForm() Ở ĐÂU KHÁC
        public DashboardForm(DashboardService service)
        {
            InitializeComponent();
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        private void menuChangePassword_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider
                .GetRequiredService<ChangePasswordForm>(
                )
                .ShowDialog();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            var now = DateTime.Now;

            lblTotalRooms.Text = _service.TotalRooms().ToString();
            lblRentedRooms.Text =
                _service.RoomsByStatus(RoomStatus.Occupied).ToString();
            lblEmptyRooms.Text =
                _service.RoomsByStatus(RoomStatus.Empty).ToString();

            lblActiveContracts.Text =
                _service.ActiveContracts(ContractStatus.Active).ToString();

            lblRevenue.Text =
                _service.MonthlyRevenue(now.Month, now.Year).ToString("N0") + " VNĐ";

            lblUnpaidInvoices.Text =
                _service.UnpaidInvoices().ToString();
        }
    }
}
