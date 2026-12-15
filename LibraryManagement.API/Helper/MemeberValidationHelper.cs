using LibraryManagement.API.DTOs;

namespace LibraryManagement.API.Helper
{
    public static class MemeberValidationHelper
    {
        public static void IsValid(CreateMemberDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException(
                    "Member Name  is required.", nameof(dto.Name));

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException(
                    "Member Email is required.", nameof(dto.Email));
        }
    }
}
