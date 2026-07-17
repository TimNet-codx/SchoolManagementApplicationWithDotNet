using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            this._departmentRepository = departmentRepository;
        }

        [HttpGet("All-Departments")]
        public async Task<ActionResult<List<Department>>> GetAllDepartmentAsync()
        {
            var departments = await _departmentRepository.GetAllDepartmentAsync();

            return Ok(departments);
        }

        [HttpGet("Single-Department/{id}")]
        public async Task<ActionResult<Department>> GetSingleDepartmentAsync(int id)
        {
            var singleDepartment = await _departmentRepository.GetSingleDepartmentAsync(id);

            return Ok(singleDepartment);
        }

        [HttpPost("Add-Department")]
        public async Task<ActionResult<Department>> AddNewDepartmentAsync(Department department)
        {
            var newDepartment = await _departmentRepository.AddNewDepartmentAsync(department);

            return Ok(newDepartment);
        }

        [HttpPut("Update-Department")]
        public async Task<ActionResult<Department>> UpdateDepartmentAsync(Department department)
        {
            var updateDepartment = await _departmentRepository.UpdateDepartmentAsync(department);

            return Ok(updateDepartment);
        }

        [HttpDelete("Delete-Department/{id}")]
        public async Task<ActionResult<Department>> DeleteDepartmentAsync(int id)
        {
            var deleteDepartment = await _departmentRepository.DeleteDepartmentAsync(id);

            return Ok(deleteDepartment);
        }    
            
    }
}
