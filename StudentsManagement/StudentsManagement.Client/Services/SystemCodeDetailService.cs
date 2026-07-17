using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class SystemCodeDetailService : ISystemCodeDetailRepository
    {
        private readonly HttpClient _httpClient;

        public SystemCodeDetailService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<SystemCodeDetail> AddAsync(SystemCodeDetail mod)
        {
            var data = await _httpClient.PostAsJsonAsync("api/SystemCodeDetails/Add-SystemCodeDetail", mod);
            var response = await data.Content.ReadFromJsonAsync<SystemCodeDetail>();

            return response;
        }

        public async Task<SystemCodeDetail> DeleteAsync(int id)
        {
            var data = await _httpClient.DeleteAsync($"api/SystemCodeDetails/Delete-SystemCodeDetail/{id}");
            var response = await data.Content.ReadFromJsonAsync<SystemCodeDetail>();

            return response;
        }

        public async Task<List<SystemCodeDetail>> GetAllAsync()
        {
            var data = await _httpClient.GetAsync("api/SystemCodeDetails/All-SystemCodeDetails");
            var response = await data.Content.ReadFromJsonAsync<List<SystemCodeDetail>>();

            return response;
        }

        public async Task<List<SystemCodeDetail>> GetByCodeAsync(string code)
        {
            var data = await _httpClient.GetAsync($"api/SystemCodeDetails/AllByCode/{code}");
            var response = await data.Content.ReadFromJsonAsync<List<SystemCodeDetail>>();

            return response;
        }

        public async Task<SystemCodeDetail> GetByIdAsync(int id)
        {
            var data = await _httpClient.GetAsync($"api/SystemCodeDetails/Single-SystemCodeDetails/{id}");
            var response = await data.Content.ReadFromJsonAsync<SystemCodeDetail>();

            return response;
        }

        public async Task<SystemCodeDetail> UpdateAsync(SystemCodeDetail mod)
        {
            var data = await _httpClient.PostAsJsonAsync($"api/SystemCodeDetails/Update-SystemCodeDetail", mod);
            var response = await data.Content.ReadFromJsonAsync<SystemCodeDetail>();

            return response;
        }
    }
}
