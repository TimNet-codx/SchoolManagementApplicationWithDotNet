using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentController : ControllerBase
    {
        private readonly IParentRepository _parentRepository;

        public ParentController(IParentRepository parentRepository)
        {
            this._parentRepository = parentRepository;
        }

        [HttpGet("All-Parents")]
        public async Task<ActionResult<List<Parent>>> GetAllParentAsync()
        {
            var parent = await _parentRepository.GetAllParentAsync();

            return Ok(parent);
        }

        [HttpGet("Single-Parent/{id}")]
        public async Task<ActionResult<Parent>> GetSingleParentAsync(int id)
        {
            var parent = await _parentRepository.GetSingleParentAsync(id);

            return Ok(parent);
        }

        [HttpPost("Add-Parent")]
        public async Task<ActionResult<Parent>> AddNewParentAsync(Parent parent)
        {
            var newParent = await _parentRepository.AddNewParentAsync(parent);

            return Ok(newParent);
        }

        [HttpPut("Update-Parent")]
        public async Task<ActionResult<Parent>> UpdateParentAsync(Parent parent)
        {
            var updateParent = await _parentRepository.UpdateParentAsync(parent);

            return Ok(updateParent);
        }

        [HttpDelete("Delete-Parent/{id}")]
        public async Task<ActionResult<Parent>> DeleteParentAsync(int id)
        {
            var deleteParent = await _parentRepository.DeleteParentAsync(id);

            return Ok(deleteParent);
        }

    }
}
