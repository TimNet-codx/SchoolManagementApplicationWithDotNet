using StudentsManagement.Shared.Models;

namespace StudentsManagement.Client.StudentRepository
{
    public interface IDepartmentRepository
    {
        Task<Department> AddNewDepartmentAsync(Department department);
        Task<Department> UpdateDepartmentAsync(Department department);
        Task<Department> DeleteDepartmentAsync(int departmentId);
        Task<List<Department>> GetAllDepartmentAsync();
        Task<Department> GetSingleDepartmentAsync(int departmentId);
    }
}
