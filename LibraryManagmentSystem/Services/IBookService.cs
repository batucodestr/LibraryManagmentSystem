using static LibraryManagmentSystem.DTOs.BookDTOs;

namespace LibraryManagmentSystem.Services
{
    public interface IBookService
    {
        Task<List<BookResponse>> GetAllAsync();
        Task<BookResponse> GetByIdAsync(int id);
        Task<BookResponse> CreateAsync(CreateBookRequest request);
        Task<BookResponse> UpdateAsync(int id, UpdateBookRequest request);
        Task DeleteAsync(int id);
    }
}
