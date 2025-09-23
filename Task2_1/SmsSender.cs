namespace Task2_1
{
    public class SmsSender: INotificationSender
    {
        public void SendNotification(string to, string message, string service)
        {
            // Симуляция отправки sms
            Console.WriteLine($"{service} для {to}: {message}");
        }
    }
}
