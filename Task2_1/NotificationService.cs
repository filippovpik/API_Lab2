namespace Task2_1
{
    public class NotificationService
    {        
        private readonly ILogger _logger;
        private readonly Dictionary<string, INotificationSender> _senders;        

        public NotificationService(ILogger filelogger, IEnumerable<INotificationSender> senders)
        {            
            _logger = filelogger;
            _senders=senders.ToDictionary(s=>s.Type, StringComparer.OrdinalIgnoreCase);
        }

        public void SendNotification(string message, string recipient, string service)
        {
            // Логика подготовки уведомления
            string formattedMessage = $"Уведомление: {message}";

            // Отправка уведомления и логирование
            if (_senders.TryGetValue(service, out var sender))
            {
                sender.SendNotification(recipient, formattedMessage, service);
                _logger.Log($"Отправлено уведомление для {recipient} через {service} ");
            }            
            
            else
            {
                Console.WriteLine("Введён некорректный сервис");                
            }
        }
    }
}
