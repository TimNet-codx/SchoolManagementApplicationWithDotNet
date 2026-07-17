using Microsoft.EntityFrameworkCore;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Data;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Services
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context)
        {
            this._context = context;
        }
        public async Task<Book> AddNewBookAsync(Book book)
        {
            book.CreatedById = "Macro Code";
            book.CreatedOn = DateTime.Now;
            if (book == null) return null;

            var newBook = _context.Books.Add(book).Entity;
            await _context.SaveChangesAsync();

            return newBook;
        }

        public async Task<Book> DeleteBookAsync(int bookId)
        {
            var deleteBook = await _context.Books.Where(b => b.Id == bookId).FirstOrDefaultAsync();

            if (deleteBook == null) return null;

            _context.Books.Remove(deleteBook);
            await _context.SaveChangesAsync();

            return deleteBook;
        }

        public async Task<List<Book>> GetAllBookAsync()
        {
            var bookList = await _context.Books.Include(x => x.BookCategory).ToListAsync();

            return bookList;
        }

        public async Task<Book> GetSingleBookAsync(int bookId)
        {
            var book = await _context.Books.Where(b => b.Id == bookId).FirstOrDefaultAsync();

            if (book == null) return null;

            return book;
        }

        public async Task<Book> UpdateBookAsync(Book book)
        {
            if (book == null) return null;

            var updateBook = _context.Books.Update(book).Entity;
            await _context.SaveChangesAsync();

            return updateBook;
        }
    }
}
