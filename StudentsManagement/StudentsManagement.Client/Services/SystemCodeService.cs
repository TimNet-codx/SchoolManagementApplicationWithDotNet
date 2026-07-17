using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class SystemCodeService :ISystemCodeRepository
    {
        private readonly HttpClient _httpClient;

        public SystemCodeService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<SystemCode> AddAsync(SystemCode mod)
        {
            var data = await _httpClient.PostAsJsonAsync("api/SystemCodes/Add-SystemCode", mod);
            var response = await data.Content.ReadFromJsonAsync<SystemCode>();

            return response;
        }

        public async Task<SystemCode> DeleteAsync(int id)
        {
            var data = await _httpClient.DeleteAsync($"api/SystemCodes/Delete-SystemCode{id}");
            var response = await data.Content.ReadFromJsonAsync<SystemCode>();

            return response;
        }

        public async Task<List<SystemCode>> GetAllAsync()
        {
            var data = await _httpClient.GetAsync("api/SystemCodes/All-SystemCodes");
            var response = await data.Content.ReadFromJsonAsync<List<SystemCode>>();

            return response;
        }

        public async Task<SystemCode> GetByIdAsync(int id)
        {
            var data = await _httpClient.GetAsync($"api/SystemCodes/Single-SystemCode/{id}");
            var response = await data.Content.ReadFromJsonAsync<SystemCode>();

            return response;
        }

        public async Task<SystemCode> UpdateAsync(SystemCode mod)
        {
            var data = await _httpClient.PostAsJsonAsync($"api/SystemCodes/Update-SystemCode", mod);
            var response = await data.Content.ReadFromJsonAsync<SystemCode>();

            return response;
        }
    }
}
