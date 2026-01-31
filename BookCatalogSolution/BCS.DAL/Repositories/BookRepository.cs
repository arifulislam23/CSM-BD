using BCS.DAL.DbContext;
using BCS.DAL.Interfaces;
using BCS.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace BCS.DAL.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllAsync(string? searchString = null, string? sortOrder = null)
        {
            var query = _context.Books
                .AsNoTracking()
                .Where(b => b.DeleteAt == null);

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
            }

            query = sortOrder switch
            {
                "title_desc" => query.OrderByDescending(b => b.Title),
                "year_asc" => query.OrderBy(b => b.PublishedYear),
                "year_desc" => query.OrderByDescending(b => b.PublishedYear),
                _ => query.OrderBy(b => b.Title),
            };

            return await query.Select(b => new Book
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                PublishedYear = b.PublishedYear,
                Price = b.Price
            }).ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task<Book> AddAsync(Book book)
        {
            var entry = await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id, int? deletedByUserId = null)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                if (deletedByUserId.HasValue)
                {
                    // Soft delete
                    book.DeleteAt = DateTime.UtcNow;
                    book.DeletedByUserId = deletedByUserId;
                    _context.Books.Update(book);
                }
                else
                {
                    // Hard delete
                    _context.Books.Remove(book);
                }

                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }
    }
}
