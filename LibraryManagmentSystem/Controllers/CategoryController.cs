using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManagmentSystem.Services;
using LibraryManagmentSystem.DTOs;

namespace LibraryManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await categoryService.GetAllAsync();
            return Ok(authors);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryDTOs.CategoryRequest request)
        {
            var createdCategory = await categoryService.CreateAsync(request);
            return StatusCode(StatusCodes.Status201Created, createdCategory);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await categoryService.DeleteAsync(id);
            return NoContent();
        }
    }
}
