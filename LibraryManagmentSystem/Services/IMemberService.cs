using static LibraryManagmentSystem.DTOs.MemberDTOs;

namespace LibraryManagmentSystem.Services
{
    public interface IMemberService
    {
        Task<List<MemberResponse>> GetAllAsync();
        Task<MemberResponse> GetByIdAsync(int id);
        Task<MemberResponse> CreateAsync(CreateMemberRequest request);
        Task<MemberResponse> UpdateAsync(int id, UpdateMemberRequest request);
        Task DeleteAsync(int id);
    }
}
