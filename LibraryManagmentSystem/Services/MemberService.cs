using LibraryManagmentSystem.Data;
using LibraryManagmentSystem.Exceptions;
using LibraryManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using static LibraryManagmentSystem.DTOs.MemberDTOs;

namespace LibraryManagmentSystem.Services
{
    public class MemberService(LibraryDBContext db) : IMemberService
    {
        public async Task<List<MemberResponse>> GetAllAsync()
        {
            return await db.Members
                .Select(member => new MemberResponse(
                    member.Id,
                    member.FullName,
                    member.Email,
                    member.PhoneNumber,
                    member.CreatedAt,
                    member.Loans.Count(loan => loan.ReturnDate == null)))
                .ToListAsync();
        }

        public async Task<MemberResponse> GetByIdAsync(int id)
        {
            var member = await db.Members
                .Where(member => member.Id == id)
                .Select(member => new MemberResponse(
                    member.Id,
                    member.FullName,
                    member.Email,
                    member.PhoneNumber,
                    member.CreatedAt,
                    member.Loans.Count(loan => loan.ReturnDate == null)))
                .FirstOrDefaultAsync();

            if (member == null)
            {
                throw new KeyNotFoundException($"Member with ID {id} not found.");
            }

            return member;
        }

        public async Task<MemberResponse> CreateAsync(CreateMemberRequest request)
        {
            var emailExists = await db.Members
                .AnyAsync(member => member.Email == request.Email);

            if (emailExists)
            {
                throw new BusinessException("A member with this email already exists.");
            }

            var member = new Member
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber
            };

            db.Members.Add(member);
            await db.SaveChangesAsync();

            return new MemberResponse(
                member.Id,
                member.FullName,
                member.Email,
                member.PhoneNumber,
                member.CreatedAt,
                0);
        }

        public async Task<MemberResponse> UpdateAsync(int id, UpdateMemberRequest request)
        {
            var member = await db.Members.FindAsync(id);
            if (member == null)
            {
                throw new KeyNotFoundException($"Member with ID {id} not found.");
            }

            var emailExists = await db.Members
                .AnyAsync(existing => existing.Email == request.Email && existing.Id != id);

            if (emailExists)
            {
                throw new BusinessException("A member with this email already exists.");
            }

            member.FullName = request.FullName;
            member.Email = request.Email;
            member.PhoneNumber = request.PhoneNumber;

            await db.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var member = await db.Members
                .Include(member => member.Loans)
                .FirstOrDefaultAsync(member => member.Id == id);

            if (member == null)
            {
                throw new KeyNotFoundException($"Member with ID {id} not found.");
            }

            if (member.Loans.Any(loan => loan.ReturnDate == null))
            {
                throw new BusinessException("A member with active loans cannot be deleted.");
            }

            db.Members.Remove(member);
            await db.SaveChangesAsync();
        }
    }
}
