using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCS.BLL.Services.Book.DTOs;

namespace BCS.BLL.Services.Books
{
    public interface IBookService
    {
        Task<List<BookDTO>> GetAllBooksAsync(string? searchString = null, string? sortOrder = null);
        Task<BookDTO?> GetBookByIdAsync(int id);
        Task<int> CreateBookAsync(BookDTO bookDto);
        Task<bool> UpdateBookAsync(BookDTO bookDto);
        Task<bool> DeleteBookAsync(int id, int? deletedByUserId = null);
    }
}
