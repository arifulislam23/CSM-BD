using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCS.BLL.Services.User
{
    public interface IUserService
    {
        Task<bool> ValidateUserAsync(string username, string password);
        Task<bool> RegisterUserAsync(string username, string password);
        Task<int?> GetUserIdByUsernameAsync(string username);
    }
}
