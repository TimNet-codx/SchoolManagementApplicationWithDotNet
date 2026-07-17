using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherRepository _teacherRepository;

        public TeacherController(ITeacherRepository teacherRepository)
        {
            this._teacherRepository = teacherRepository;
        }

        [HttpGet("All-Teachers")]
        public async Task<ActionResult<List<Teacher>>> GetAllTeacherAsync()
        {
            var teacher = await _teacherRepository.GetAllTeacherAsync();

            return Ok(teacher);
        }

        [HttpGet("Single-Teacher/{id}")]
        public async Task<ActionResult<Teacher>> GetSingleTeacherAsync(int id)
        {
            var teacher = await _teacherRepository.GetSingleTeacherAsync(id);

            return Ok(teacher);
        }

        [HttpPost("Add-Teacher")]
        public async Task<ActionResult<Teacher>> AddNewTeacherAsync(Teacher teacher)
        {
            var newTeacher = await _teacherRepository.AddNewTeacherAsync(teacher);

            return Ok(newTeacher);
        }

        [HttpPut("Update-Teacher")]
        public async Task<ActionResult<Teacher>> UpdateTeacherAsync(Teacher teacher)
        {
            var updateTeacher = await _teacherRepository.UpdateTeacherAsync(teacher);

            return Ok(updateTeacher);
        }

        [HttpDelete("Delete-Teacher/{id}")]
        public async Task<ActionResult<Teacher>> DeleteTeacherAsync(int id)
        {
            var deleteTeacher = await _teacherRepository.DeleteTeacherAsync(id);

            return Ok(deleteTeacher);
        }
    }
}
