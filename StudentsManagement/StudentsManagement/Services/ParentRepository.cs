using Microsoft.EntityFrameworkCore;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Data;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Services
{
    public class ParentRepository : IParentRepository
    {
        private readonly ApplicationDbContext _context;

        public ParentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Parent> AddNewParentAsync(Parent parent)
        {
            if (parent == null) return null;

            var newParent = _context.Parents.Add(parent).Entity;
            await _context.SaveChangesAsync();

            return newParent;
        }

        public async Task<Parent> DeleteParentAsync(int parentId)
        {
            var deleteParent = await _context.Parents.Where(x => x.Id == parentId).FirstOrDefaultAsync();

            if (deleteParent == null) return null;

            _context.Parents.Remove(deleteParent);
            await _context.SaveChangesAsync();

            return deleteParent;
        }

        public async Task<List<Parent>> GetAllParentAsync()
        {
            var parentList = await _context.Parents.Include(x => x.Student).ToListAsync();

            return parentList;
        }
        public async Task<Parent> GetSingleParentAsync(int parentId)
        {
            var parent = await _context.Parents.Where(x => x.Id == parentId).FirstOrDefaultAsync();
            if (parent == null) return null;
            return parent;
        }

        public async Task<Parent> UpdateParentAsync(Parent parent)
        {
            if (parent == null) return null;

            var updateParent =  _context.Parents.Update(parent).Entity;
            await _context.SaveChangesAsync();

            return updateParent;
        }

        
    }
}
