using LibraryManagmentSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManagmentSystem.DTOs;

namespace LibraryManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController(IBookService bookService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await bookService.GetAllAsync();
            return Ok(books);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await bookService.GetByIdAsync(id);
            return Ok(book);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookDTOs.CreateBookRequest request)
        {
            var createdBook = await bookService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BookDTOs.UpdateBookRequest request)
        {
            var updatedBook = await bookService.UpdateAsync(id, request);
            return Ok(updatedBook);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await bookService.DeleteAsync(id);
            return NoContent();
        }
    }
}
