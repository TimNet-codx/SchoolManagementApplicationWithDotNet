using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsManagement.Shared.Models;
using StudentsManagement.Client.StudentRepository;

namespace StudentsManagement.Controllers
{
    [Route("api/[controller]")]
    //[Route("api/Student")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            this._studentRepository = studentRepository;
        }

        [HttpGet("All-Students")]
        public async Task<ActionResult<List<Student>>> GetAllStudentsAsync()
        {
            var students = await _studentRepository.GetAllStudentsAsync();

            return Ok(students);
        }

        [HttpGet("Single-Student/{id}")]
        public async Task<ActionResult<Student>> GetSingleStudentAsync(int id)
        {
            var student = await _studentRepository.GetStudentByIdAsync(id);

            return Ok(student);
        }

        [HttpPost("Add-Student")]
        public async Task<ActionResult<Student>> AddNewStudentsAsync(Student student)
        {
            var newStudent = await _studentRepository.AddStudentAsync(student);

            return Ok(newStudent);
        }

     /*   [HttpPost("Add-Student")]
        public async Task<ActionResult<Student>> AddNewStudentsAsync([FromBody] Student student)
        {
            if (student == null)
                return BadRequest("Student data is null or invalid.");

            var newStudent = await _studentRepository.AddStudentAsync(student);
            return Ok(newStudent);
        }*/


        [HttpPut("Update-Student")]
        public async Task<ActionResult<Student>> UpdateStudentsAsync(Student student)
        {
            var updateStudent = await _studentRepository.UpdateStudentAsync(student);

            return Ok(updateStudent);
        }


        [HttpDelete("Delete-Student")]
        public async Task<ActionResult<Student>> DeleteStudentAsync(int id)
        {
            var deleteStudent = await _studentRepository.DeleteStudentAsync(id);

            return Ok(deleteStudent);
        }
    }
}
