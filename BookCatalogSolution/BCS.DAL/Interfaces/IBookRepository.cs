using System.Collections.Generic;
using System.Threading.Tasks;
using BCS.Entities.Entities;

namespace BCS.DAL.Interfaces
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync(string? searchString = null, string? sortOrder = null);
        Task<Book?> GetByIdAsync(int id);
        Task<Book> AddAsync(Book book);
        Task<bool> UpdateAsync(Book book);
        Task<bool> DeleteAsync(int id, int? deletedByUserId = null);
    }
}
