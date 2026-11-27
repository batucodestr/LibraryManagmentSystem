using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManagmentSystem.Services;
using static LibraryManagmentSystem.DTOs.MemberDTOs;

namespace LibraryManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController(IMemberService memberService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await memberService.GetAllAsync();
            return Ok(members);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await memberService.GetByIdAsync(id);
            return Ok(member);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberRequest request)
        {
            var member = await memberService.CreateAsync(request);
            return Ok(member);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateMemberRequest request)
        {
            var member = await memberService.UpdateAsync(id, request);
            return Ok(member);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await memberService.DeleteAsync(id);
            return Ok();
        }
    }
}
