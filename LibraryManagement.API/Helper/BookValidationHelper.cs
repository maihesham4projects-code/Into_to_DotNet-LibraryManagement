using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Helper
{
    public static class BookValidationHelper
    {
        public static void IsValid(CreateBookDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException(
                    "Book title is required.", nameof(dto.Title));

            if (string.IsNullOrWhiteSpace(dto.Author))
                throw new ArgumentException(
                    "Book author is required.", nameof(dto.Author));
        }
    }
}
