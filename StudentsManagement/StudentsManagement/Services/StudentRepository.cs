using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Shared.Models;
using StudentsManagement.Client.StudentRepository;

namespace StudentsManagement.Services
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        //Contructor
        public StudentRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            // if (student == null) throw new ArgumentNullException();
            if (student == null) return null;

            var newStudent = _context.Students.Add(student).Entity;
            await _context.SaveChangesAsync();

            return newStudent;
        }

        public async Task<Student> DeleteStudentAsync(int studentId)
        {
            var student = await _context.Students.Where(x => x.Id == studentId).FirstOrDefaultAsync();
            //if (student == null) throw new ArgumentNullException();
            if (student == null) return null;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return student;

        }

        //public async Task<List<Student>> GetAllStudentsAsync()
        //{
        //    var students = await _context.Students.ToListAsync();

        //    return students;
        //}
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.Include(s => s.Country).Include(s => s.Gender).ToListAsync();
        }

        public async Task<Student> GetStudentByIdAsync(int studentId)
        {
            var singleStudent = await _context.Students.Where(x => x.Id == studentId).Include(s => s.Country).Include(s => s.Gender).FirstOrDefaultAsync();
            //if (singleStudent == null) throw new ArgumentNullException();
            if (singleStudent == null) return null;
      
            return singleStudent;
        }

        public async Task<Student> UpdateStudentAsync(Student student)
        {
            //if (student == null) throw new ArgumentNullException();
            if (student == null) return null;

            var newStudent = _context.Students.Update(student).Entity;
            await _context.SaveChangesAsync();

            return newStudent;
        }
    }
}
