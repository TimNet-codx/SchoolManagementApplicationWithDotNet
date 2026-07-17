using StudentsManagement.Client.StudentRepository;
using StudentsManagement.Shared.Models;
using System.Net.Http.Json;

namespace StudentsManagement.Client.Services
{
    public class BookService : IBookRepository
    {
        private readonly HttpClient _httpClient;

        public BookService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }
        public async Task<Book> AddNewBookAsync(Book book)
        {
            var newBook = await _httpClient.PostAsJsonAsync("api/Book/Add-Book", book);
            var response = await newBook.Content.ReadFromJsonAsync<Book>();

            return response;
        }

        public async Task<Book> DeleteBookAsync(int bookId)
        {
            var deleteBook = await _httpClient.DeleteAsync("api/Book/Delete-Book");
            var response = await deleteBook.Content.ReadFromJsonAsync<Book>();

            return response;
        }

        public async Task<List<Book>> GetAllBookAsync()
        {
            var bookList = await _httpClient.GetAsync("api/Book/All-Books");
            var response = await bookList.Content.ReadFromJsonAsync<List<Book>>();

            return response;
        }

        public async Task<Book> GetSingleBookAsync(int bookId)
        {
            var singleBook = await _httpClient.GetAsync("api/Book/Single-Book");
            var response = await singleBook.Content.ReadFromJsonAsync<Book>();

            return response;
        }

        public async Task<Book> UpdateBookAsync(Book book)
        {
            var updateBook = await _httpClient.PutAsJsonAsync("api/Book/Update-Book", book);
            var response = await updateBook.Content.ReadFromJsonAsync<Book>();

            return response;
        }
    }
}
