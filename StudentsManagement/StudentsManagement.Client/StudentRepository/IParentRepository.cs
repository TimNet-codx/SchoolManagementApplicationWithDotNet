using StudentsManagement.Shared.Models;

namespace StudentsManagement.Client.StudentRepository
{
    public interface IParentRepository
    {
        Task<Parent> AddNewParentAsync(Parent parent);
        Task<Parent> UpdateParentAsync(Parent parent);
        Task<Parent> DeleteParentAsync(int parentId);
        Task<List<Parent>> GetAllParentAsync();
        Task<Parent> GetSingleParentAsync(int parentId);
    }
}
