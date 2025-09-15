using LibraryApi.Dtos;
using LibraryApi.Models;

namespace LibraryApi.Mapping
{
    public static class BookMapper
    {
        public static GetBookDto ToGetBookDto(Book book)
        {
            return new GetBookDto
            {
                Id = book.Id, 
                Title = book.Title, 
                Author = book.Author, 
                IsRead = book.IsRead,
                Rating = book.Rating ?? 0,
                CreateDate = book.CreateDate,
            };
        }

        public static Book UpdateBookFromDto(Book book, UpdateBookDto dto)
        {
            book.IsRead = dto.IsRead;
            book.Rating = dto.Rating;
            return book;
        }
        
        public static Book CreateBookFromDto(CreateBookDto dto)
        {
            return new Book
            {
                Title = dto.Title, 
                Author = dto.Author,
                IsRead = dto.IsRead,
                Rating = dto.Rating,
            };
        }   
        
    }
}
