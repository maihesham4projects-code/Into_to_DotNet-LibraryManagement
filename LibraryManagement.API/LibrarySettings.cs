namespace LibraryManagement.API
{
    public class LibrarySettings
    {
        public string NotificationProvider { get; set; } = "Email";

        public int MaximumBorrowedBooks { get; set; } = 5;
    }
}
