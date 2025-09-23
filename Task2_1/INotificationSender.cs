namespace Task2_1
{
    public interface INotificationSender
    {
        string Type { get; }
        public void SendNotification(string to, string message, string service);
    }
}
