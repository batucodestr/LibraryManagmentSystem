using static LibraryManagmentSystem.DTOs.CategoryDTOs;

namespace LibraryManagmentSystem.Services
{
    public interface ICategoryService
    {
        Task<CategoryResponse> CreateAsync(CategoryRequest request);
        Task<List<CategoryResponse>> GetAllAsync();
        Task DeleteAsync(int id);
    }
}
