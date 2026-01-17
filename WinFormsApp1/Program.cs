using System;
using System.Configuration;
using System.Windows.Forms;
using BLL;
using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace UI
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            using var scope = ServiceProvider.CreateScope();
            var sp = scope.ServiceProvider;

            using (var f = sp.GetRequiredService<fLogin>())
            {
                if (f.ShowDialog() != DialogResult.OK) return;
                AppSession.CurrentUser = f.LoginUser;
            }

            Application.Run(sp.GetRequiredService<fQuanLySinhVien>());
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            var conn = ConfigurationManager.ConnectionStrings["FateDbConnectionString"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(conn))
                throw new InvalidOperationException("Missing connection string 'FateDbConnectionString'.");

            services.AddDbContext<FATEContext>(opt => opt.UseSqlServer(conn));

            services.AddScoped<IAuthDAL, AuthDAL>();
            services.AddScoped<ISinhVienDAL, SinhVienDAL>();
            services.AddScoped<ILopHocDAL, LopHocDAL>();
            services.AddScoped<IMonHocDAL, MonHocDAL>();
            services.AddScoped<INganhHocDAL, NganhHocDAL>();
            services.AddScoped<IKetQuaDAL, KetQuaDAL>();

            services.AddScoped<IAuthBLL, AuthBLL>();
            services.AddScoped<ISinhVienBLL, SinhVienBLL>();
            services.AddScoped<ILopHocBLL, LopHocBLL>();
            services.AddScoped<IMonHocBLL, MonHocBLL>();
            services.AddScoped<INganhHocBLL, NganhHocBLL>();
            services.AddScoped<IKetQuaBLL, KetQuaBLL>();
            services.AddScoped<IThongKeBLL, ThongKeBLL>();

            services.AddTransient<fLogin>();
            services.AddTransient<fQuanLySinhVien>();
            services.AddTransient<fQuanLyLopHoc>();
            services.AddTransient<fQuanLyMonHoc>();
            services.AddTransient<fQuanLyDiem>();
            services.AddTransient<fThongKe>();
        }
    }
}
