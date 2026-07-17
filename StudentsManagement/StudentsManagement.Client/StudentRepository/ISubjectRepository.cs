using StudentsManagement.Shared.Models;

namespace StudentsManagement.Client.StudentRepository
{
    public interface ISubjectRepository
    {
        Task<Subject> AddNewSubjectAsync(Subject subject);
        Task<Subject> UpdateSubjectAsync(Subject subject);
        Task<Subject> DeleteSubjectAsync(int subjectId);
        Task<List<Subject>> GetAllSubjectsAsync();
        Task<Subject> GetSingleSubjectAsync(int subjectId);
    }
}
