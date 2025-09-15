using LibraryApi.Dtos;
using LibraryApi.Models;

namespace LibraryApi.Interfaces
{
    public interface IBookService
    {
        Task<List<GetBookDto>> GetAllAsync();
        Task<GetBookDto?> GetByIdAsync(int id);
        Task<List<GetBookDto>?> GetByTitleAsync(string title);
        Task<GetBookDto> CreateAsync(CreateBookDto dto);
        Task<GetBookDto?> UpdateAsync(int id, UpdateBookDto bookModel);
        Task<bool> DeleteAsync(int id);
    }
}
