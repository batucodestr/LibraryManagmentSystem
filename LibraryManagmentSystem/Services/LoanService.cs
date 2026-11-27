using LibraryManagmentSystem.Data;
using LibraryManagmentSystem.Exceptions;
using LibraryManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using static LibraryManagmentSystem.DTOs.LoanDTOs;

namespace LibraryManagmentSystem.Services
{

    public class LoanService(LibraryDBContext db) : ILoanService
    {
        private IQueryable<LoanResponse> GetLoans()
        {
            return db.Loans.Select(l => new LoanResponse
            {
                Id = l.Id,
                BookId = l.BookId,
                BookTitle = l.Book.Title,
                MemberId = l.MemberId,
                MemberName = l.Member.FullName,
                LoanDate = l.LoanDate,
                DueDate = l.DueDate,
                ReturnDate = l.ReturnDate,
            });
        }

        public async Task<List<LoanResponse>> GetAllAsync()
        {
            return await GetLoans().ToListAsync();
        }
        public async Task<List<LoanResponse>> GetAllByMemberIdAsync(int memberId)
        {
            var member = await db.Members.FindAsync(memberId);
            if (member == null)
                throw new KeyNotFoundException($"Member with id {memberId} not found.");

            return await GetLoans().Where(l => l.MemberId == memberId).ToListAsync();
        } 
        public async Task<List<LoanResponse>> GetOverdueAsync()
        {
            return await GetLoans().Where(l => l.ReturnDate == null && l.DueDate < DateTime.UtcNow).ToListAsync();
        }
        public async Task<LoanResponse> BorrowAsync(CreateLoanRequest request)
        {
            var now = DateTime.UtcNow;
            var book = await db.Books.FindAsync(request.BookId);
            if (book == null)
                throw new KeyNotFoundException($"Book with id {request.BookId} not found.");
            if (book.Stock <= 0)
                throw new BusinessException($"'{book.Title}' dont have any stock.");
            var member = await db.Members.FindAsync(request.MemberId);

            if (member == null)
                throw new KeyNotFoundException($"Member with id {request.MemberId} not found.");

            var activeLoanCount = await db.Loans
               .CountAsync(l => l.MemberId == member.Id && l.ReturnDate == null);

            if (activeLoanCount >= 3)
                throw new BusinessException($"Member '{member.FullName}' has reached the maximum number of active loans (3).");

            var hasOverdue = await db.Loans
                .AnyAsync(l => l.MemberId == member.Id && l.ReturnDate == null && l.DueDate < now);

            if (hasOverdue)
                throw new BusinessException("Member has overdue books.");


            var loan = new Loan
            {
                BookId = book.Id,
                MemberId = member.Id,
                LoanDate = now,
                DueDate = now.AddDays(14) // 2 haftalık bir bitiş periyodu varsayalım
            };
            db.Loans.Add(loan);
            book.Stock--; // Stoktan 1 azalt
            await db.SaveChangesAsync();
            return new LoanResponse
            {
                Id = loan.Id,
                BookId = book.Id,
                BookTitle = book.Title,
                MemberId = member.Id,
                MemberName = member.FullName,
                LoanDate = loan.LoanDate,
                DueDate = loan.DueDate,
                ReturnDate = loan.ReturnDate
            };
        }

        public async Task<LoanResponse> ReturnAsync(int loanId)
        {
            var loan = await db.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan is null)
                throw new KeyNotFoundException($"Loan with id {loanId} not found.");

            if (loan.ReturnDate is not null)
                throw new BusinessException($"Loan with id {loanId} has already been returned.");

            loan.ReturnDate = DateTime.UtcNow;
            loan.Book.Stock++;

            await db.SaveChangesAsync();

            return await GetLoans().FirstAsync(l => l.Id == loanId);
        }
    }
}
