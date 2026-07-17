using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class DepartmentService : IDepartmentRepository
    {
        private readonly HttpClient _httpClient;

        public DepartmentService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }
        public async Task<Department> AddNewDepartmentAsync(Department department)
        {
            var newDepartment = await _httpClient.PostAsJsonAsync("api/Department/Add-Department", department);
            var response = await newDepartment.Content.ReadFromJsonAsync<Department>();

            return response;

        }

        public async Task<Department> DeleteDepartmentAsync(int departmentId)
        {
            var deleteDepartment = await _httpClient.DeleteAsync("api/Department/Delete-Department");
            var response = await deleteDepartment.Content.ReadFromJsonAsync<Department>();

            return response;
        }

        public async Task<List<Department>> GetAllDepartmentAsync()
        {
            var departmentList = await _httpClient.GetAsync("api/Department/All-Departments");
            var response = await departmentList.Content.ReadFromJsonAsync<List<Department>>();

            return response;
        }

        public async Task<Department> GetSingleDepartmentAsync(int departmentId)
        {
            var singleDepartment = await _httpClient.GetAsync("api/Department/Single-Department");
            var response = await singleDepartment.Content.ReadFromJsonAsync<Department>();

            return response;
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            var updateDepartment = await _httpClient.PutAsJsonAsync("api/Department/Update-Department", department);
            var response = await updateDepartment.Content.ReadFromJsonAsync<Department>();

            return response;
        }
    }
}
