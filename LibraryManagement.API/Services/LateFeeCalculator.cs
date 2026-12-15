namespace LibraryManagement.API.Services
{
    public class LateFeeCalculator
    {
        public decimal Calculate(
            DateTime dueDate,
            DateTime returnedDate,
            string membershipType)
        {
            int lateDays = Math.Max(
                0, (returnedDate.Date - dueDate.Date).Days);

            decimal dailyRate = membershipType == "Premium" ? 2 : 5;

            return lateDays * dailyRate;
        }
    }
}
