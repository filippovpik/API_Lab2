using System.Security.Cryptography.X509Certificates;
using System.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace Task2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string service = GetService("Введите способ отправки Email или SMS");

            ServiceCollection services = new ServiceCollection();

            services.AddSingleton<INotificationSender, EmailSender>();
            services.AddSingleton<INotificationSender, SmsSender>();
            services.AddSingleton<ILogger, FileLogger>();
            services.AddSingleton<NotificationService>();

            ServiceProvider provider = services.BuildServiceProvider();

            //var emailSender = provider.GetRequiredService<EmailSender>();
            var notificationService = provider.GetRequiredService<NotificationService>();

            notificationService.SendNotification("Ваш заказ готов", "Контакт клиента", service);
            Console.WriteLine("Нажмите любую клавишу");
            Console.ReadKey();
        }

        private static string GetService(string message)
        {
            Console.WriteLine(message);
            var input = Console.ReadLine();
            if (input == null)
            {                
                return "Ошибка";
            }
            else
            {
                return input;
            }
        }
    }
}
