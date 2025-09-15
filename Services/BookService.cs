using LibraryApi.Dtos;
using LibraryApi.Interfaces;
using LibraryApi.Mapping;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;
        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetBookDto>> GetAllAsync()
        {
            var books = await _repository.GetAllAsync();
            return books.Select(BookMapper.ToGetBookDto).ToList();
        }

        public async Task<GetBookDto?> GetByIdAsync(int id)
        {
            var book = await _repository.GetByIdAsync(id);
            return BookMapper.ToGetBookDto(book);
        }

        public async Task<List<GetBookDto>?> GetByTitleAsync(string title)
        {
            var books = await _repository.GetByTitleAsync(title);
            return books?.Select(BookMapper.ToGetBookDto).ToList();
        }

        public async Task<GetBookDto> CreateAsync(CreateBookDto dto)
        {
            var book = BookMapper.CreateBookFromDto(dto);
            book.CreateDate = DateTime.Now;
            var created = await _repository.CreateAsync(book);
            return BookMapper.ToGetBookDto(created);
        }

        public async Task<GetBookDto?> UpdateAsync(int id, UpdateBookDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return null;
            existing.IsRead = dto.IsRead;
            existing.Rating = dto.Rating;
            var updated = await _repository.UpdateAsync(id, existing);
            return BookMapper.ToGetBookDto(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _repository.ExistsAsync(id))
                return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
