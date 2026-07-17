using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class SubjectService : ISubjectRepository
    {
        private readonly HttpClient _httClient;

        public SubjectService(HttpClient httpClient)
        {
            this._httClient = httpClient;
        }
        public async Task<Subject> AddNewSubjectAsync(Subject subject)
        {
            var newSubject = await _httClient.PostAsJsonAsync("api/Subject/Add-Subject", subject);
            var response = await newSubject.Content.ReadFromJsonAsync<Subject>();

            return response;
        }

        public async Task<Subject> DeleteSubjectAsync(int subjectId)
        {
            var deleteSubject = await _httClient.DeleteAsync("api/Subject/Delete-Subject");
            var response = await deleteSubject.Content.ReadFromJsonAsync<Subject>();

            return response;
        }

        public async Task<List<Subject>> GetAllSubjectsAsync()
        {
            var subjects = await _httClient.GetAsync("api/Subject/All-Subjects");
            var response = await subjects.Content.ReadFromJsonAsync<List<Subject>>();

            return response;
        }

        public async Task<Subject> GetSingleSubjectAsync(int subjectId)
        {
            var singleSubject = await _httClient.GetAsync("api/Subject/Single-Subject");
            var response = await singleSubject.Content.ReadFromJsonAsync<Subject>();

            return response;
        }

        public async Task<Subject> UpdateSubjectAsync(Subject subject)
        {
            var updateSubject = await _httClient.PutAsJsonAsync("api/Subject/Update-Subject", subject);
            var response = await updateSubject.Content.ReadFromJsonAsync<Subject>();

            return response;
        }
    }
}
