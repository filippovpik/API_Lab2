namespace Task2_1
{
    public class EmailSender: INotificationSender
    {
        public void SendNotification(string to, string message, string service)
        {
            // Симуляция отправки email
            Console.WriteLine($"{service} для {to}: {message}");
        }
    }
}
