namespace Task2_1
{
    public interface INotificationSender
    {
        public void SendNotification(string to, string message, string service);
    }
}
