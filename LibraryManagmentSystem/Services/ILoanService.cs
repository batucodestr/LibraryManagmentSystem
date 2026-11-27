using static LibraryManagmentSystem.DTOs.LoanDTOs;

namespace LibraryManagmentSystem.Services
{
    public interface ILoanService
    {
        Task<List<LoanResponse>> GetAllAsync();
        Task<List<LoanResponse>> GetAllByMemberIdAsync(int memberId);
        Task<List<LoanResponse>> GetOverdueAsync();
        Task<LoanResponse> BorrowAsync(CreateLoanRequest request);
        Task<LoanResponse> ReturnAsync(int loanId);
    }
}
