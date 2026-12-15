using LibraryManagement.API.DTOs;
using LibraryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly MemberService _memberService;

        public MembersController()
        {
            _memberService = new MemberService();
        }

        [HttpPost]
        public IActionResult Register(CreateMemberDTO dto)
        {
            try
            {
                _memberService.RegisterMember(dto);
                return Ok("Member registered successfully.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An unexpected error occurred.{ex.Message}");
            }
        }
    }
}
