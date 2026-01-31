using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BCS.BLL.Services.Book.DTOs;
using BCS.DAL.Interfaces;

namespace BCS.BLL.Services.Books
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepository, IUserRepository userRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<List<BookDTO>> GetAllBooksAsync(string? searchString = null, string? sortOrder = null)
        {
            var books = await _bookRepository.GetAllAsync(searchString, sortOrder);

            var dtos = _mapper.Map<List<BookDTO>>(books);

            return dtos;
        }
        public async Task<BookDTO?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return null;

            var dto = _mapper.Map<BookDTO>(book);

            if (dto.CreatedByUserId.HasValue)
            {
                var user = await _userRepository.GetByIdAsync(dto.CreatedByUserId.Value);
                dto.CreatedByName = user?.Username ?? string.Empty;
            }

            if (dto.UpdatedByUserId.HasValue)
            {
                var user = await _userRepository.GetByIdAsync(dto.UpdatedByUserId.Value);
                dto.UpdatedByName = user?.Username ?? string.Empty;
            }

            return dto;
        }

        public async Task<int> CreateBookAsync(BookDTO bookDto)
        {
            var entity = _mapper.Map<BCS.Entities.Entities.Book>(bookDto);
            if (entity.CreateAt == default) entity.CreateAt = DateTime.UtcNow;
            var created = await _bookRepository.AddAsync(entity);
            return created.Id;
        }

        public async Task<bool> UpdateBookAsync(BookDTO bookDto)
        {
            var existing = await _bookRepository.GetByIdAsync(bookDto.Id);
            if (existing == null) return false;

            existing.Title = bookDto.Title;
            existing.Author = bookDto.Author;
            existing.PublishedYear = bookDto.PublishedYear;
            existing.Price = bookDto.Price;

            existing.UpdateAt = bookDto.UpdateAt ?? DateTime.UtcNow;
            if (bookDto.UpdatedByUserId.HasValue)
            {
                existing.UpdatedByUserId = bookDto.UpdatedByUserId;
            }

            return await _bookRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteBookAsync(int id, int? deletedByUserId = null)
        {
            return await _bookRepository.DeleteAsync(id, deletedByUserId);
        }
    }
}
