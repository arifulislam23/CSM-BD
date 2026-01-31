using System.Threading.Tasks;
using BCS.Entities.Entities;

namespace BCS.DAL.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(int id);
        Task<User> AddAsync(User user);
    }
}
