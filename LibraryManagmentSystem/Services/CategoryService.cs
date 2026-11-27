using LibraryManagmentSystem.Data;
using LibraryManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using static LibraryManagmentSystem.DTOs.BookDTOs;
using static LibraryManagmentSystem.DTOs.CategoryDTOs;


namespace LibraryManagmentSystem.Services
{
    public class CategoryService(LibraryDBContext db) : ICategoryService
    {
        public async Task<List<CategoryResponse>> GetAllAsync() 
        {
            return await db.Categories
                .Select(b => new CategoryResponse(
                    b.Id,
                    b.Name,
                    b.Books.Count
                    ))
                .ToListAsync();
        }
        public async Task<CategoryResponse> CreateAsync(CategoryRequest request) 
        {
            var newCategory = new Category
            {
                Name = request.Name,
            };
            db.Categories.Add(newCategory);
            await db.SaveChangesAsync();
            return new CategoryResponse(
                newCategory.Id,
                newCategory.Name,
                0
            );
        }
        public async Task DeleteAsync(int id)
        {
            var category = await db.Categories.FindAsync(id);
            if (category == null) 
            {
                throw new KeyNotFoundException($"Book with ID {id} not found.");
            }
            db.Categories.Remove(category);
            await db.SaveChangesAsync();
        }
    }
}
