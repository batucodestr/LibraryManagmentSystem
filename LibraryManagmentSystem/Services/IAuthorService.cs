using static LibraryManagmentSystem.DTOs.AuthorDTOs;

namespace LibraryManagmentSystem.Services;

public interface IAuthorService
{
    Task<List<AuthorResponse>> GetAllAsync();
    Task<AuthorResponse> GetByIdAsync(int id);
    Task<AuthorResponse> CreateAsync(CreateAuthorRequest request);
    Task<AuthorResponse> UpdateAsync(int id, UpdateAuthorRequest request);
    Task DeleteAsync(int id);
}