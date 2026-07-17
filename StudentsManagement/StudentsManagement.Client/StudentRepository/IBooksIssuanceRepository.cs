using StudentsManagement.Shared.Models;

namespace StudentsManagement.Client.StudentRepository
{
    public interface IBooksIssuanceRepository
    {
        Task<BookIssuance> AddNewBookIssuanceAsync(BookIssuance bookIssuance); 
        Task<BookIssuance> UpdateBookIssuanceAsync(BookIssuance bookIssuance);
        Task<BookIssuance> ReturnBookIssuanceAsync(BookIssuance bookIssuance);

        Task<BookIssuance> DeleteBookIssuanceAsync(int id);
        Task<List<BookIssuance>> GetAllBookIssuanceAsync();
        Task<BookIssuance> GetByIdBookIssuanceAsync(int id);
    }
}
