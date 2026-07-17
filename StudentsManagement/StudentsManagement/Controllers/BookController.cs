using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;

        public BookController(IBookRepository bookRepository)
        {
            this._bookRepository = bookRepository;
        }

        [HttpGet("All-Books")]
        public async Task<ActionResult<List<Book>>> GetAllBookAsync()
        {
            var books = await _bookRepository.GetAllBookAsync();

            return Ok(books);
        }

        [HttpGet("Single-Book/{id}")]
        public async Task<ActionResult<Book>> GetSingleBookAsync(int id)
        {
            var book = await _bookRepository.GetSingleBookAsync(id);

            return Ok(book);
        }

        [HttpPost("Add-Book")]
        public async Task<ActionResult<Book>> AddNewBookAsync(Book book)
        {
            var newBook = await _bookRepository.AddNewBookAsync(book);

            return Ok(newBook);
        }

        [HttpPut("Update-Book")]
        public async Task<ActionResult<Book>> UpdateBookAsync(Book book)
        {
            var updateBook = await _bookRepository.UpdateBookAsync(book);

            return Ok(updateBook);
        }

        [HttpDelete("Delete-Book/{id}")]
        public async Task<ActionResult<Book>> DeleteBookAsync(int id)
        {
            var deleteBook = await _bookRepository.DeleteBookAsync(id);

            return Ok(deleteBook);
        }
    }
}
