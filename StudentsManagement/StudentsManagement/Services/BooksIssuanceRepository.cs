
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Data;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Services
{
    public class BooksIssuanceRepository : IBooksIssuanceRepository
    {
        private readonly ApplicationDbContext _context;

        public BooksIssuanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BookIssuance> AddNewBookIssuanceAsync(BookIssuance bookIssuance)
        {
            var issuesStatus = await _context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "BookIssuanceStatus" && x.Code == "Issued").FirstOrDefaultAsync();
            bookIssuance.StatusId = issuesStatus.Id;
            bookIssuance.CreatedById = "";
            bookIssuance.CreatedOn = DateTime.Now;
            if (bookIssuance == null) return null;

            var newBookIssuance = _context.BookIssuanceHistory.Add(bookIssuance).Entity;
            await _context.SaveChangesAsync();

            return newBookIssuance;
        }

        public async Task<BookIssuance> UpdateBookIssuanceAsync(BookIssuance bookIssuance)
        {
            if (bookIssuance == null) return null;

            var updateBookIssuance = _context.BookIssuanceHistory.Update(bookIssuance).Entity;
            await _context.SaveChangesAsync();

            return updateBookIssuance;
        }
        public async Task<BookIssuance> ReturnBookIssuanceAsync(BookIssuance bookIssuance)
        {
            if (bookIssuance == null) return null;

            var returnedStatus = await _context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "BookIssuanceStatus" && x.Code == "Returned").FirstOrDefaultAsync();
            bookIssuance.StatusId = returnedStatus.Id;

            var returnBookIssuance = _context.BookIssuanceHistory.Update(bookIssuance).Entity;
            await _context.SaveChangesAsync();

            return returnBookIssuance;
        }

        public async Task<BookIssuance> DeleteBookIssuanceAsync(int id)
        {
            var deleteBookIssuance = await _context.BookIssuanceHistory.Where(b => b.Id == id).FirstOrDefaultAsync();

            if (deleteBookIssuance == null) return null;

            _context.BookIssuanceHistory.Remove(deleteBookIssuance);
            await _context.SaveChangesAsync();

            return deleteBookIssuance;
        }

        public async Task<List<BookIssuance>> GetAllBookIssuanceAsync()
        {
            var bookIssuanceList = await _context.BookIssuanceHistory.Include(x => x.Student).Include(x => x.Class).Include(x => x.Book).Include(x => x.Status).ToListAsync();


            return bookIssuanceList;
        }

        public async Task<BookIssuance> GetByIdBookIssuanceAsync(int id)
        {
            var bookIssuance = await _context.BookIssuanceHistory.Where(b => b.Id == id).FirstOrDefaultAsync();

            if (bookIssuance == null) return null;

            return bookIssuance;
        }

       
    }
}
