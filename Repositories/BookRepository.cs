using LibraryApi.Data;
using LibraryApi.Interfaces;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace LibraryApi.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public Task<List<Book>> GetAllAsync()
        {
            return _context.Books.ToListAsync();
        }

        public Task<Book?> GetByIdAsync(int id)
        {
            return _context.Books.FindAsync(id).AsTask();
        }
        
        public Task<List<Book>> GetByTitleAsync(string title)
        {
            return _context.Books.Where(b => b.Title.ToLower()
                    .Contains(title.ToLower()))
                .ToListAsync();
        }

        public async Task<Book> CreateAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<Book> UpdateAsync(int id, Book book)
        {
            book.UpdateDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<Book> DeleteAsync(int id)
        {
            var bookModel = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            _context.Books.Remove(bookModel);
            await _context.SaveChangesAsync();
            return bookModel;
        }

        public Task<bool> ExistsAsync(int id)
        {
            return _context.Books.AnyAsync(b => b.Id == id);
        }
    }
}
