using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Interfaces;
using LibraryApi.Models;
using LibraryApi.Repositories;
using LibraryApi.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;
        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpGet(Name = "GetBooks")]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _service.GetAllAsync();
            return Ok(books);
        }  

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _service.GetByIdAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpGet("{title}")]
        public async Task<IActionResult> GetBooksByTitle(string title)
        {
            var books = await _service.GetByTitleAsync(title);
            return books == null ? NotFound() : Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(CreateBookDto dto)
        { 
            var newBook = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, UpdateBookDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var result = await _service.DeleteAsync(id);

            return result ? NoContent() : NotFound();
        }

    }
}
