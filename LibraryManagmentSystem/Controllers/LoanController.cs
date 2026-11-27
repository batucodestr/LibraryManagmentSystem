using LibraryManagmentSystem.Services;
using Microsoft.AspNetCore.Mvc;
using static LibraryManagmentSystem.DTOs.LoanDTOs;

namespace LibraryManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoansController(ILoanService loanService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await loanService.GetAllAsync());
        }

        [HttpGet("member/{memberId}")]
        public async Task<IActionResult> GetAllByMemberId(int memberId)
        {
            return Ok(await loanService.GetAllByMemberIdAsync(memberId));
        }

        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdue()
        {
            return Ok(await loanService.GetOverdueAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Borrow([FromBody] CreateLoanRequest request)
        {
            var loan = await loanService.BorrowAsync(request);
            return Created($"/api/loans/{loan.Id}", loan);
        }

        [HttpPost("{id}/return")]
        public async Task<IActionResult> Return(int id)
        {
            return Ok(await loanService.ReturnAsync(id));
        }
    }
}