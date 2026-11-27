using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManagmentSystem.Services;
using LibraryManagmentSystem.DTOs;

namespace LibraryManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController(IAuthorService authorService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await authorService.GetAllAsync();
            return Ok(authors);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var author = await authorService.GetByIdAsync(id);
            return Ok(author);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorDTOs.CreateAuthorRequest request)
        {
            var createdAuthor = await authorService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = createdAuthor.Id }, createdAuthor);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AuthorDTOs.UpdateAuthorRequest request)
        {
            var updatedAuthor = await authorService.UpdateAsync(id, request);
            return Ok(updatedAuthor);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await authorService.DeleteAsync(id);
            return NoContent();
        }
    }
}
