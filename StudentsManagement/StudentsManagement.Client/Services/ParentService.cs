using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class ParentService : IParentRepository
    {
        private readonly HttpClient _httpClient;

        public ParentService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<Parent> AddNewParentAsync(Parent parent)
        {
            var newParent = await _httpClient.PostAsJsonAsync("api/Parent/Add-Parent", parent);
            var response = await newParent.Content.ReadFromJsonAsync<Parent>();

            return response;
        }

        public async Task<Parent> DeleteParentAsync(int parentId)
        {
            var deletedParent = await _httpClient.DeleteAsync("api/Parent/Delete-Parent");
            var response = await deletedParent.Content.ReadFromJsonAsync<Parent>();

            return response;
        }

        public async Task<List<Parent>> GetAllParentAsync()
        {
            var allParents = await _httpClient.GetAsync("api/Parent/All-Parents");
            var response = await allParents.Content.ReadFromJsonAsync<List<Parent>>();

            return response;
        }

        public async Task<Parent> GetSingleParentAsync(int parentId)
        {
            var singleParent = await _httpClient.GetAsync("api/Parent/Single-Parent");
            var response = await singleParent.Content.ReadFromJsonAsync<Parent>();

            return response;
        }

        public async Task<Parent> UpdateParentAsync(Parent parent)
        {
            var updateParent = await _httpClient.PutAsJsonAsync("api/Parent/Update-Parent", parent);
            var response = await updateParent.Content.ReadFromJsonAsync<Parent>();

            return response;
        }
    
    }
}
