using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksIssuanceController : ControllerBase
    {
        private readonly IBooksIssuanceRepository _booksIssuanceRepository;

        public BooksIssuanceController(IBooksIssuanceRepository booksIssuanceRepository)
        {
            this._booksIssuanceRepository = booksIssuanceRepository;
        }

        [HttpGet("AllBooksIssuance")]
        public async Task<ActionResult<List<BookIssuance>>> GetAllBookIssuanceAsync()
        {
            var booksIssuance = await _booksIssuanceRepository.GetAllBookIssuanceAsync();

            return Ok(booksIssuance);
        }

        [HttpGet("SingleBookIssuance/{id}")]
        public async Task<ActionResult<BookIssuance>> GetByIdBookIssuanceAsync(int id)
        {
            var bookIssuance = await _booksIssuanceRepository.GetByIdBookIssuanceAsync(id);

            return Ok(bookIssuance);
        }

        [HttpPost("AddNewBookIssuance")]
        public async Task<ActionResult<BookIssuance>> AddNewBookIssuanceAsync(BookIssuance bookIssuance)
        {
            var newBookIssuance = await _booksIssuanceRepository.AddNewBookIssuanceAsync(bookIssuance);

            return Ok(newBookIssuance);
        }

        [HttpPut("UpdateBookIssuance")]
        public async Task<ActionResult<BookIssuance>> UpdateBookIssuanceAsync(BookIssuance bookIssuance)
        {
            var updateBookIssuance = await _booksIssuanceRepository.UpdateBookIssuanceAsync(bookIssuance);

            return Ok(updateBookIssuance);
        }
        [HttpPut("ReturnBookIssuance")]
        public async Task<ActionResult<BookIssuance>> ReturnBookIssuanceAsync(BookIssuance bookIssuance)
        {
            var returnBookIssuance = await _booksIssuanceRepository.ReturnBookIssuanceAsync(bookIssuance);

            return Ok(returnBookIssuance);
        }

        [HttpDelete("DeleteBookIssuance/{id}")]
        public async Task<ActionResult<BookIssuance>> DeleteBookIssuanceAsync(int id)
        {
            var deleteBookIssuance = await _booksIssuanceRepository.DeleteBookIssuanceAsync(id);

            return Ok(deleteBookIssuance);
        }   
    }
}
