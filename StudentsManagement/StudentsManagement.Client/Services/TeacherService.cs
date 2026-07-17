using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class TeacherService : ITeacherRepository
    {
        private readonly HttpClient _httpClient;

        public TeacherService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<Teacher> AddNewTeacherAsync(Teacher teacher)
        {
            var newTeacher = await _httpClient.PostAsJsonAsync("api/Teacher/Add-Teacher", teacher);
            var response = await newTeacher.Content.ReadFromJsonAsync<Teacher>();

            return response;
        }

        public async Task<Teacher> DeleteTeacherAsync(int teacherId)
        {
            var deleteTeacher = await _httpClient.DeleteAsync("api/Teacher/Delete-Teacher/");
            var response = await deleteTeacher.Content.ReadFromJsonAsync<Teacher>();

            return response;
        }

        public async Task<List<Teacher>> GetAllTeacherAsync()
        {
            var teacherList = await _httpClient.GetAsync("api/Teacher/All-Teachers");
            var response = await teacherList.Content.ReadFromJsonAsync<List<Teacher>>();

            return response;
        }

        public async Task<Teacher> GetSingleTeacherAsync(int teacherId)
        {
            var singleTeacher = await _httpClient.GetAsync("api/Teacher/Single-Teacher");
            var response = await singleTeacher.Content.ReadFromJsonAsync<Teacher>();

            return response;
        }

        public async Task<Teacher> UpdateTeacherAsync(Teacher teacher)
        {
            var updateTeacher = await _httpClient.PutAsJsonAsync("api/Teacher/Update-Teacher", teacher);
            var response = await updateTeacher.Content.ReadFromJsonAsync<Teacher>();

            return response;
        }
    }
}
