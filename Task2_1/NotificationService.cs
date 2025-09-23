namespace Task2_1
{
    public class NotificationService
    {        
        private ILogger _logger;
        private INotificationSender _emailSender;
        private INotificationSender _smsSender;

        public NotificationService(ILogger filelogger, INotificationSender emailsender, INotificationSender smssender)
        {
            _smsSender= smssender;
            _emailSender = emailsender;
            _logger = filelogger;
        }

        public void SendNotification(string message, string recipient, string service)
        {
            // Логика подготовки уведомления
            string formattedMessage = $"Уведомление: {message}";

            // Отправка уведомления и логирование
            if (service == "Email")
            {
                _emailSender.SendNotification(recipient, formattedMessage, service);
                _logger.Log($"Отправлено уведомление для {recipient} ");
            }
            else if (service == "SMS")
            {
                _smsSender.SendNotification(recipient, formattedMessage, service);
                _logger.Log($"Отправлено уведомление для {recipient} ");
            }
            else
            {
                Console.WriteLine("Введён некорректный сервис");                
            }
        }
    }
}
