using Moq;
using Xunit;
using AutoMapper;
using BCS.BLL.Services.Books;
using BCS.BLL.Services.Book.DTOs;
using BCS.DAL.Interfaces;
using BCS.Entities.Entities;
using BCS.BLL.Mapping;

namespace BCS.Tests.Services
{
    public class BookServiceTests
    {
        private readonly Mock<IBookRepository> _bookRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly IMapper _mapper;
        private readonly BookService _bookService;

        public BookServiceTests()
        {
            _bookRepoMock = new Mock<IBookRepository>();
            _userRepoMock = new Mock<IUserRepository>();

            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<MappingProfile>();
            });
            _mapper = config.CreateMapper();

            _bookService = new BookService(_bookRepoMock.Object, _userRepoMock.Object, _mapper);
        }

        [Fact]
        public async Task GetBookByIdAsync_ShouldReturnBookDTO_WhenBookExists()
        {
            var bookId = 1;
            var fakeBook = new Book { Id = bookId, Title = "Clean Code", Author = "Robert C. Martin" };

            _bookRepoMock.Setup(repo => repo.GetByIdAsync(bookId))
                         .ReturnsAsync(fakeBook);

            var result = await _bookService.GetBookByIdAsync(bookId);

            Assert.NotNull(result);
            Assert.Equal("Clean Code", result.Title);
            Assert.Equal(bookId, result.Id);
        }

        [Fact]
        public async Task CreateBookAsync_ShouldCallAddAsync_AndReturnNewId()
        {
            // Arrange
            var bookDto = new BookDTO { Title = "Test Book", Author = "Author" };
            var fakeBookEntity = _mapper.Map<Book>(bookDto);
            fakeBookEntity.Id = 10;

            _bookRepoMock.Setup(repo => repo.AddAsync(It.IsAny<Book>()))
                         .ReturnsAsync(fakeBookEntity);

            // Act
            var result = await _bookService.CreateBookAsync(bookDto);

            // Assert
            Assert.Equal(10, result);
            _bookRepoMock.Verify(repo => repo.AddAsync(It.IsAny<Book>()), Times.Once);
        }

        [Fact]
        public async Task UpdateBookAsync_ShouldReturnFalse_WhenBookDoesNotExist()
        {
            // Arrange
            var bookDto = new BookDTO { Id = 99, Title = "Non-existent" };

            _bookRepoMock.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
                         .ReturnsAsync((Book)null);

            // Act
            var result = await _bookService.UpdateBookAsync(bookDto);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteBookAsync_ShouldReturnTrue_WhenDeleteIsSuccessful()
        {
            // Arrange
            _bookRepoMock.Setup(repo => repo.DeleteAsync(It.IsAny<int>(), It.IsAny<int?>()))
                         .ReturnsAsync(true);

            // Act
            var result = await _bookService.DeleteBookAsync(1, 1);

            // Assert
            Assert.True(result);
        }
    }
}