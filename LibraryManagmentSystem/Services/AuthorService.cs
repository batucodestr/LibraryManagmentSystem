using LibraryManagmentSystem.Data;
using LibraryManagmentSystem.Exceptions;
using LibraryManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using static LibraryManagmentSystem.DTOs.AuthorDTOs;

namespace LibraryManagmentSystem.Services
{
    public class AuthorService(LibraryDBContext db) : IAuthorService
    {
        public async Task<List<AuthorResponse>> GetAllAsync()
        {
            return await db.Authors
                .Select(a => new AuthorResponse(
                    a.Id,
                    a.FullName,
                    a.Biography,
                    a.BirthYear,
                    a.Books.Count))
                .ToListAsync();
        }

        public async Task<AuthorResponse> GetByIdAsync(int id)
        {
            return await db.Authors
            .Where(a => a.Id == id)
            .Select(a => new AuthorResponse(a.Id, a.FullName, a.Biography, a.BirthYear, a.Books.Count))
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException($"Author with ID {id} not found.");
        }

        public async Task<AuthorResponse> CreateAsync(CreateAuthorRequest request)
        {
            var newAuthor = new Author
            {
                FullName = request.FullName,
                Biography = request.Biography,
                BirthYear = request.BirthYear
            };

            var entry = await db.Authors.AddAsync(newAuthor);
            await db.SaveChangesAsync();

            return new AuthorResponse(
                entry.Entity.Id,
                entry.Entity.FullName,
                entry.Entity.Biography,
                entry.Entity.BirthYear,
                0);
        }

        public async Task<AuthorResponse> UpdateAsync(int id, UpdateAuthorRequest request)
        {
            var author = await db.Authors.FindAsync(id);
            var bookCount = await db.Books.CountAsync(b => b.AuthorId == id);
            if (author == null)
            {
                throw new KeyNotFoundException($"Author with ID {id} not found.");
            }

            author.FullName = request.FullName;
            author.Biography = request.Biography;
            author.BirthYear = request.BirthYear;

            await db.SaveChangesAsync();

            return new AuthorResponse(
                author.Id,
                author.FullName,
                author.Biography,
                author.BirthYear,
                bookCount
            );
        }

        public async Task DeleteAsync(int id)
        {
            var author = await db.Authors.FindAsync(id);
            if (author == null)
            {
                throw new KeyNotFoundException($"Author with ID {id} not found.");
            }
            if (await db.Books.AnyAsync(b => b.AuthorId == id)) 
            { 
                throw new BusinessException("Kitabı olan bir yazar silinemez.");
            }

        db.Authors.Remove(author);
            await db.SaveChangesAsync();

        }
    }
}
