namespace LibraryManagement.API.DTOs
{
    public class CreateMemberDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string MembershipType { get; set; }
    }
}
