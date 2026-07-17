using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class BooksIssuanceService : IBooksIssuanceRepository
    {
        private readonly HttpClient _httpClient;

        public BooksIssuanceService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }
        public async Task<BookIssuance> AddNewBookIssuanceAsync(BookIssuance bookIssuance)
        {
            var newBookIssuance = await _httpClient.PostAsJsonAsync("api/BooksIssuance/AddNewBookIssuance", bookIssuance);
            var response = await newBookIssuance.Content.ReadFromJsonAsync<BookIssuance>();

            return response;
        }

        public async Task<BookIssuance> DeleteBookIssuanceAsync(int id)
        {
            var deleteBookIssuance = await _httpClient.DeleteAsync("api/BooksIssuance/DeleteBookIssuance");
            var response = await deleteBookIssuance.Content.ReadFromJsonAsync<BookIssuance>();

            return response;
        }

        public async Task<List<BookIssuance>> GetAllBookIssuanceAsync()
        {
            var booksIssuance = await _httpClient.GetAsync("api/BooksIssuance/AddNewBookIssuance");
            var response = await booksIssuance.Content.ReadFromJsonAsync<List<BookIssuance>>();

            return response;
        }

        public async Task<BookIssuance> GetByIdBookIssuanceAsync(int id)
        {
            var getSingleBookIssuance = await _httpClient.GetAsync("api/BooksIssuance/SingleBookIssuance");
            var response = await getSingleBookIssuance.Content.ReadFromJsonAsync<BookIssuance>();

            return response;
        }

        public async Task<BookIssuance> ReturnBookIssuanceAsync(BookIssuance bookIssuance)
        {
            var returnBookIssuance = await _httpClient.PutAsJsonAsync("api/BooksIssuance/ReturnBookIssuance", bookIssuance);
            var response = await returnBookIssuance.Content.ReadFromJsonAsync<BookIssuance>();

            return response;
        }

        public async Task<BookIssuance> UpdateBookIssuanceAsync(BookIssuance bookIssuance)
        {
            var updateBookIssuance = await _httpClient.PutAsJsonAsync("api/BooksIssuance/UpdateBookIssuance", bookIssuance);
            var response = await updateBookIssuance.Content.ReadFromJsonAsync<BookIssuance>();

            return response;
        }
    }
}
