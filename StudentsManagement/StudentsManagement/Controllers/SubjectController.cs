using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;

namespace StudentsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectController(ISubjectRepository subjectRepository)
        {
            this._subjectRepository = subjectRepository;
        }

        [HttpGet("All-Subjects")]
        public async Task<ActionResult<List<Subject>>> GetAllSubjectsAsync()
        {
            var subjects = await _subjectRepository.GetAllSubjectsAsync();

            return Ok(subjects);
        }

        [HttpGet("Single-Subject/{id}")]
        public async Task<ActionResult<Subject>> GetSingleSubjectAsync(int id)
        {
            var subject = await _subjectRepository.GetSingleSubjectAsync(id);

            return Ok(subject);
        }

        [HttpPost("Add-Subject")]
        public async Task<ActionResult<Subject>> AddNewSubjectAsync(Subject subject)
        {
            var newSubject = await _subjectRepository.AddNewSubjectAsync(subject);

            return Ok(newSubject);
        }

        [HttpPut("Update-Subject")]
        public async Task<ActionResult<Subject>> UpdateSubjectAsync(Subject subject)
        {
            var updateSubject = await _subjectRepository.UpdateSubjectAsync(subject);
            return Ok(updateSubject);
        }
    }
}
