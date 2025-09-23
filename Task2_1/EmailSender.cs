namespace Task2_1
{
    public class EmailSender: INotificationSender
    {
        public string Type => "Email";
        public void SendNotification(string to, string message, string service)
        {
            // Симуляция отправки email
            Console.WriteLine($"Email для {to}: {message}");
        }
    }
}
