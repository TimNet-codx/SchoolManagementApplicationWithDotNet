using Microsoft.EntityFrameworkCore;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Data;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Services
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ApplicationDbContext _context;
        public TeacherRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<Teacher> AddNewTeacherAsync(Teacher teacher)
        {
            if (teacher == null) return null;

            var newTeacher = _context.Teachers.Add(teacher).Entity;
            await _context.SaveChangesAsync();

            return newTeacher;
        }

        public async Task<Teacher> DeleteTeacherAsync(int teacherId)
        {
            var deleteTeacher = await _context.Teachers.Where(t => t.Id == teacherId).FirstOrDefaultAsync();

            if (deleteTeacher == null) return null;

            _context.Teachers.Remove(deleteTeacher);
            await _context.SaveChangesAsync();

            return deleteTeacher;
        }

        public async Task<List<Teacher>> GetAllTeacherAsync()
        {
            var teacherList = await _context.Teachers.Include(t => t.Designation).Include(t => t.Gender).ToListAsync();

            return teacherList;
        }

        public async Task<Teacher> GetSingleTeacherAsync(int teacherId)
        {
            var teacher = await _context.Teachers.Where(t => t.Id == teacherId).FirstOrDefaultAsync();

            if (teacher == null) return null;

            return teacher;
        }

        public async Task<Teacher> UpdateTeacherAsync(Teacher teacher)
        {
            if (teacher == null) return null;

            var teacherUpdate = _context.Teachers.Update(teacher).Entity;
            await _context.SaveChangesAsync();

            return teacherUpdate;
        }
    }
}
