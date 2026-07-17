using Microsoft.EntityFrameworkCore;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Data;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Services
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Subject> AddNewSubjectAsync(Subject subject)
        {
            subject.CreatedById = "Macro Code";
            subject.CreatedOn = DateTime.Now;
            if (subject == null) return null;

            var newSubject = _context.Subjects.Add(subject).Entity;
            await _context.SaveChangesAsync();

            return newSubject;
        }

        public async Task<Subject> DeleteSubjectAsync(int subjectId)
        {
            var subjectToDelete = await _context.Subjects.Where(s => s.Id == subjectId).FirstOrDefaultAsync();
            if (subjectToDelete == null) return null;

            _context.Subjects.Remove(subjectToDelete);
            await _context.SaveChangesAsync();

            return subjectToDelete;
        }

        public async Task<List<Subject>> GetAllSubjectsAsync()
        {
            return await _context.Subjects.ToListAsync();
        }

        public async Task<Subject> GetSingleSubjectAsync(int subjectId)
        {
            var subject = await _context.Subjects.Where(s => s.Id == subjectId).FirstOrDefaultAsync();
            if (subject == null) return null;

            return subject;
        }

        public async Task<Subject> UpdateSubjectAsync(Subject subject)
        {
            if (subject == null) return null;

            var updateSubject = _context.Subjects.Update(subject).Entity;
            await _context.SaveChangesAsync();

            return updateSubject;
        }
    }
}
