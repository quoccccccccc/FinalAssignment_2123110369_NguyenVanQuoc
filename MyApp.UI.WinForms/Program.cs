using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Interfaces.Services;
using MyApp.Application.Interfaces.UnitOfWork;
using MyApp.Application.Services;
using MyApp.Infrastructure.Data;
using MyApp.Infrastructure.Services;
using MyApp.Infrastructure.UnitOfWork;
using MyApp.UI.WinForms.Forms;

namespace MyApp.UI.WinForms
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            // ===== 1) Load appsettings.json =====
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsetting.json", optional: false, reloadOnChange: true)
                .Build();

            // ===== 2) DbContext (BẮT BUỘC Scoped) =====
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")),
                ServiceLifetime.Scoped);

            // ===== 3) UnitOfWork + Services (Scoped) =====
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IContractService, ContractService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IUtilityMeterService, UtilityMeterService>();
            services.AddScoped<ITenantService, TenantService>();

            services.AddScoped<DashboardService>();

            // ===== 4) Forms (Transient) =====
            services.AddTransient<LoginForm>();

            services.AddTransient<RoomForm>();
            services.AddTransient<ContractForm>();
            services.AddTransient<InvoiceForm>();
            services.AddTransient<UtilityMeterForm>();
            services.AddTransient<TenantForm>();
            services.AddTransient<DashboardForm>();
            services.AddTransient<ChangePasswordForm>();

            // ❌ KHÔNG đăng ký MainForm (vì nhận User sau login)

            // ===== Build ServiceProvider =====
            ServiceProvider = services.BuildServiceProvider();

            // ===== 5) Run LoginForm =====
            try
            {
                var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
                System.Windows.Forms.Application.Run(loginForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khởi động hệ thống:\n{ex.Message}\n\n{ex.InnerException?.Message}",
                    "Lỗi nghiêm trọng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
