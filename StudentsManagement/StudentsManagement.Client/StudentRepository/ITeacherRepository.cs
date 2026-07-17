using StudentsManagement.Shared.Models;

namespace StudentsManagement.Client.StudentRepository
{
    public interface ITeacherRepository
    {
        Task<Teacher> AddNewTeacherAsync(Teacher teacher);
        Task<Teacher> UpdateTeacherAsync(Teacher teacher);
        Task<Teacher> DeleteTeacherAsync(int teacherId);
        Task<List<Teacher>> GetAllTeacherAsync();
        Task<Teacher> GetSingleTeacherAsync(int teacherId);

    }
}
