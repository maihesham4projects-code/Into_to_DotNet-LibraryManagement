namespace LibraryManagement.API.Services
{
    public interface INotificationService
    {
        void Send(string message);
    }
    public class EmailNotificationService : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email notification: {message}");
        }
    }
    public class SmsNotificationService : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS notification: {message}");
        }
    }
}
