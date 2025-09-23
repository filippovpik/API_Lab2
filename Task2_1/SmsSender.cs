namespace Task2_1
{
    public class SmsSender: INotificationSender
    {
        public string Type=>"SMS";
        public void SendNotification(string to, string message, string service)
        {
            // Симуляция отправки sms
            Console.WriteLine($"SMS для {to}: {message}");
        }
    }
}
