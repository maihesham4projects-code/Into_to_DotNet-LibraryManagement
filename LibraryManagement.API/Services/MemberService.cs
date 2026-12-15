namespace LibraryManagement.API.Services
{
    using LibraryManagement.API.DTOs;
    using LibraryManagement.API.Helper;
    using LibraryManagement.Data.Entities;
    using LibraryManagement.Data.Repositories;
  

    public class MemberService
    {
        private readonly MemberRepository _repository;

        public MemberService()
        {
           

            _repository = new MemberRepository();
        }

        public void RegisterMember(CreateMemberDTO dto)
        {
            MemeberValidationHelper.IsValid(dto);
            var member = new Member
            {
                Name = dto.Name,
                Email = dto.Email,
                MembershipType = dto.MembershipType
            };

            _repository.Add(member);
        }
    }
}
