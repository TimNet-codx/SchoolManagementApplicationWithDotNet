using StudentsManagement.Shared.Models;

namespace StudentsManagement.Client.StudentRepository
{
    public interface IBookRepository
    {
        Task<Book> AddNewBookAsync(Book book);
        Task<Book> UpdateBookAsync(Book book);
        Task<Book> DeleteBookAsync(int bookId);
        Task<List<Book>> GetAllBookAsync();
        Task<Book> GetSingleBookAsync(int bookId);
    }
}
