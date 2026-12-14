using displayForm;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Windows.Forms;
using TutorApp.Data.Context;
using TutorApp.Services;

namespace TutorApp.Form
{
    /// <summary>
    /// Точка входа в приложение SmartTutor
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var services = new ServiceCollection();
            ConfigureServices(services);

            using var serviceProvider = services.BuildServiceProvider();

            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                dbContext.Database.Migrate();
                dbContext.SeedData();
            }

            Application.Run(serviceProvider.GetRequiredService<LoginForm>());
        }

        /// <summary>
        /// Регистрация всех сервисов и форм приложения
        /// </summary>
        private static void ConfigureServices(ServiceCollection services)
        {
            string connectionString = "Host=localhost;Port=5432;Database=TutorAppDb;Username=postgres;Password=ваш_пароль;";

            services.AddDbContextFactory<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IRegistrationService, RegistrationService>();
            services.AddTransient<IAdminService, AdminService>();

            services.AddTransient<LoginForm>();
            services.AddTransient<StudentRegistrationForm>();
            services.AddTransient<TeacherRegistrationForm>();
            services.AddTransient<AdminMainForm>();
            services.AddTransient<RejectReasonForm>();
            services.AddTransient<EditUserForm>();
            services.AddTransient<DefoltForm>();
        }
    }
}