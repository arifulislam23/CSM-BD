using System;
using System.Threading.Tasks;
using BCS.DAL.Interfaces;
using BCrypt.Net;

namespace BCS.BLL.Services.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return true;
            }

            return false;
        }

        public async Task<bool> RegisterUserAsync(string username, string password)
        {
            var existingUser = await _userRepository.GetByUsernameAsync(username);
            if (existingUser != null) return false;

            var hashed = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new Entities.Entities.User
            {
                Username = username,
                PasswordHash = hashed,
                CreateAt = DateTime.UtcNow,
                CreatedByUserId = 1 // Default Admin or System
            };

            await _userRepository.AddAsync(newUser);
            return true;
        }

        public async Task<int?> GetUserIdByUsernameAsync(string username)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            return user?.Id;
        }
    }
}
