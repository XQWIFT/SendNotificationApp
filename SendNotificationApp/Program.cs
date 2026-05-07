using Microsoft.Extensions.DependencyInjection;
using SendNotificationApp.Interfaces;
using SendNotificationApp.Forms;
using SendNotificationApp.Classes;

namespace SendNotificationApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            ContainerRealization();
        }

        static void ContainerRealization()
        {
            var services = new ServiceCollection();

            services.AddSingleton<ILogger, FileLogger>();
            services.AddSingleton<INotificationService, EmailService>();
            services.AddSingleton<INotificationService, SmsService>();
            services.AddSingleton<INotificationService, PushNotificationService>();
            services.AddTransient<SendNotificationForm>();

            var provider = services.BuildServiceProvider();
            Application.Run(provider.GetRequiredService<SendNotificationForm>());
        }
    }
}