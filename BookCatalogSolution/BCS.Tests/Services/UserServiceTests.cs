using Moq;
using Xunit;
using BCS.BLL.Services.User;
using BCS.DAL.Interfaces;
using BCS.Entities.Entities;
using BCrypt.Net;

namespace BCS.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {

            _userRepoMock = new Mock<IUserRepository>();


            _userService = new UserService(_userRepoMock.Object);
        }

        [Fact]
        public async Task ValidateUserAsync_ShouldReturnTrue_WhenCredentialsAreValid()
        {
            // Arrange
            var username = "testuser";
            var password = "password123";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var fakeUser = new User { Username = username, PasswordHash = hashedPassword };

            _userRepoMock.Setup(repo => repo.GetByUsernameAsync(username))
                         .ReturnsAsync(fakeUser);

            // Act
            var result = await _userService.ValidateUserAsync(username, password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ValidateUserAsync_ShouldReturnFalse_WhenPasswordIsIncorrect()
        {
            // Arrange
            var username = "testuser";
            var correctPassword = "password123";
            var wrongPassword = "wrongpassword";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(correctPassword);

            var fakeUser = new User { Username = username, PasswordHash = hashedPassword };

            _userRepoMock.Setup(repo => repo.GetByUsernameAsync(username))
                         .ReturnsAsync(fakeUser);

            // Act
            var result = await _userService.ValidateUserAsync(username, wrongPassword);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task RegisterUserAsync_ShouldReturnTrue_WhenUsernameIsUnique()
        {
            // Arrange
            var username = "newuser";
            var password = "password123";

            _userRepoMock.Setup(repo => repo.GetByUsernameAsync(username))
                         .ReturnsAsync((User)null);

            _userRepoMock.Setup(repo => repo.AddAsync(It.IsAny<User>()))
                         .ReturnsAsync(new User { Id = 1, Username = username });

            // Act
            var result = await _userService.RegisterUserAsync(username, password);

            // Assert
            Assert.True(result);
            _userRepoMock.Verify(repo => repo.AddAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task RegisterUserAsync_ShouldReturnFalse_WhenUsernameAlreadyExists()
        {
            // Arrange
            var username = "existinguser";
            var password = "password123";

            _userRepoMock.Setup(repo => repo.GetByUsernameAsync(username))
                         .ReturnsAsync(new User { Username = username });

            // Act
            var result = await _userService.RegisterUserAsync(username, password);

            // Assert
            Assert.False(result);

            _userRepoMock.Verify(repo => repo.AddAsync(It.IsAny<User>()), Times.Never);
        }
    }
}