using Microsoft.EntityFrameworkCore;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Data;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Services
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            this._context = context;
        }
        public async Task<Department> AddNewDepartmentAsync(Department department)
        {
            department.CreatedById = "Macro Code";
            department.CreatedOn = DateTime.Now;
            if (department == null) return null;
            var newDepartment = _context.Departments.Add(department).Entity;
             await _context.SaveChangesAsync();

            return newDepartment;
        }

        public async Task<Department> DeleteDepartmentAsync(int departmentId)
        {
            var deleteDepartment = await _context.Departments.Where(d => d.Id == departmentId).FirstOrDefaultAsync();
            if (deleteDepartment == null) return null;

            _context.Departments.Remove(deleteDepartment);
            await _context.SaveChangesAsync();

            return deleteDepartment;
        }

        public async Task<List<Department>> GetAllDepartmentAsync()
        {
            var departmentList = await _context.Departments.ToListAsync();

            return departmentList;
        }

        public async Task<Department> GetSingleDepartmentAsync(int departmentId)
        {
            var department = await _context.Departments.Where(d => d.Id == departmentId).FirstOrDefaultAsync();

            if (department == null) return null;

            return department;
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            if (department == null) return null;

            var updateDepartment = _context.Departments.Update(department).Entity;
            await _context.SaveChangesAsync();

            return updateDepartment;
        }
    }
}
