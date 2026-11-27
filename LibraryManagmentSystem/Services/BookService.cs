using LibraryManagmentSystem.Data;
using LibraryManagmentSystem.Exceptions;
using LibraryManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using static LibraryManagmentSystem.DTOs.BookDTOs;

namespace LibraryManagmentSystem.Services
{
    public class BookService(LibraryDBContext db) : IBookService
    {

        private IQueryable<BookResponse> BookQuery()
        {
            return db.Books.Select(b => new BookResponse(
                b.Id,
                b.Title,
                b.ISBN,
                b.PublishedYear ?? 0,
                b.Stock,
                b.AuthorId,
                b.Author.FullName,
                b.Categories.Select(c => c.Name).ToList()));
        }

        public async Task<List<BookResponse>> GetAllAsync()
        {
            return await BookQuery().ToListAsync();
        }

        public async Task<BookResponse> GetByIdAsync(int id)
        {
            var book = await BookQuery().FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
            {
                throw new KeyNotFoundException($"Book with ID {id} not found.");
            }
            return book;
        }

        public async Task<BookResponse> CreateAsync(CreateBookRequest request)
        {
            if (await db.Books.AnyAsync(b => b.ISBN == request.ISBN))
            {
                throw new BusinessException("This ISBN is already registered.");
            }

            if (!await db.Authors.AnyAsync(a => a.Id == request.AuthorId))
            {
                throw new KeyNotFoundException($"Author with ID {request.AuthorId} not found.");
            }

            var categories = await GetCategoriesAsync(request.CategoryIds);

            var newBook = new Book
            {
                Title = request.Title,
                ISBN = request.ISBN,
                PublishedYear = request.PublishedYear,
                Stock = request.Stock!.Value,
                AuthorId = request.AuthorId!.Value,
                Categories = categories
            };

            db.Books.Add(newBook);
            await db.SaveChangesAsync();

            return await GetByIdAsync(newBook.Id);
        }

        public async Task<BookResponse> UpdateAsync(int id, UpdateBookRequest request)
        {
            var book = await db.Books
                .Include(b => b.Categories)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                throw new KeyNotFoundException($"Book with ID {id} not found.");
            }

            if (await db.Books.AnyAsync(b => b.ISBN == request.ISBN && b.Id != id))
            {
                throw new BusinessException("Bu ISBN başka bir kitapta kayıtlı.");
            }

            if (!await db.Authors.AnyAsync(a => a.Id == request.AuthorId))
            {
                throw new KeyNotFoundException($"Author with ID {request.AuthorId} not found.");
            }

            var categories = await GetCategoriesAsync(request.CategoryIds);

            book.Title = request.Title;
            book.ISBN = request.ISBN;
            book.PublishedYear = request.PublishedYear;
            book.Stock = request.Stock!.Value;
            book.AuthorId = request.AuthorId!.Value;
            book.Categories = categories;

            await db.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var book = await db.Books.FindAsync(id);
            if (book == null)
            {
                throw new KeyNotFoundException($"Book with ID {id} not found.");
            }

            if (await db.Loans.AnyAsync(l => l.BookId == id))
            {
                throw new BusinessException("Ödünç geçmişi olan bir kitap silinemez.");
            }

            db.Books.Remove(book);
            await db.SaveChangesAsync();
        }

        private async Task<List<Category>> GetCategoriesAsync(List<int> categoryIds)
        {
            var categories = await db.Categories
                .Where(c => categoryIds.Contains(c.Id))
                .ToListAsync();

            if (categories.Count != categoryIds.Distinct().Count())
            {
                throw new KeyNotFoundException("One or more categories were not found.");
            }

            return categories;
        }
    }
}