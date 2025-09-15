using System.Collections;
using LibraryApi.Models;

namespace LibraryApi.Interfaces
{
    public interface IBookRepository
    { 
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<List<Book>> GetByTitleAsync(string title);
        Task<Book> CreateAsync(Book book);
        Task<Book?> UpdateAsync(int id, Book bookModel);
        Task<Book?> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
