using LibraryManagement.API.Services;

namespace LibraryManagement.API.Factoies
{
    public class NotificationFactory
    {
        public INotificationService Create(string provider)
        {
            if (provider == "SMS")
                return new SmsNotificationService();

            return new EmailNotificationService();
        }
    }
}
