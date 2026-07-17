using StudentsManagement.Shared.Models;
using StudentsManagement.Client.StudentRepository;
using System.Net.Http.Json;
using System.Text.Json;

namespace StudentsManagement.Client.Services
{
    public class StudentService : IStudentRepository
    {
        private readonly HttpClient _httpClient;

        public StudentService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            var newStudent = await _httpClient.PostAsJsonAsync("api/Student/Add-Student", student);
            var response = await newStudent.Content.ReadFromJsonAsync<Student>();

            return response;
        }


        /*  public async Task<Student?> AddStudentAsync(Student student)
          {
              var response = await _httpClient.PostAsJsonAsync("api/Student/Add-Student", student);

              if (response.IsSuccessStatusCode)
              {
                  return await response.Content.ReadFromJsonAsync<Student>();
              }

              // Optionally: handle error response for debugging or logging
              var error = await response.Content.ReadAsStringAsync();
              Console.WriteLine($"Error adding student: {error}");

              return null; // Return null if something failed
          }*/
        /*   public async Task<Student?> AddStudentAsync(Student student)
           {
               try
               {
                   var response = await _httpClient.PostAsJsonAsync("api/Student/Add-Student", student);

                   if (response.IsSuccessStatusCode)
                   {
                       var newStudent = await response.Content.ReadFromJsonAsync<Student>();
                       return newStudent;
                   }
                   else
                   {
                       var error = await response.Content.ReadAsStringAsync();
                       Console.WriteLine($"Failed to add student: {response.StatusCode} - {error}");
                       return null;
                   }
               }
               catch (HttpRequestException ex)
               {
                   Console.WriteLine($"HTTP request failed while adding student: {ex.Message}");
                   return null;
               }
               catch (Exception ex)
               {
                   Console.WriteLine($"Unexpected error adding student: {ex.Message}");
                   return null;
               }
           }*/
        /*    public async Task<Student> AddStudentAsync(Student student)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Student/Add-Student", student);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Failed to add student: {response.StatusCode} - {error}");
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content))
                {
                    Console.WriteLine("Server returned empty response.");
                    return null;
                }

                var createdStudent = JsonSerializer.Deserialize<Student>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return createdStudent;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return null;
            }
        }*/
    

        public async Task<Student> DeleteStudentAsync(int studentId)
        {
            var deleteStudent = await _httpClient.DeleteAsync("api/Student/Delete-Student");
            var response = await deleteStudent.Content.ReadFromJsonAsync<Student>();

            return response;
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            var allStudents = await _httpClient.GetAsync("api/Student/All-Students");
            var response = await allStudents.Content.ReadFromJsonAsync<List<Student>>();

            return response;
        }

        /*   public async Task<List<Student?>> GetAllStudentsAsync()
           {
               var response = await _httpClient.GetAsync("api/Student/All-Students");

               if (response.IsSuccessStatusCode)
               {
                   return await response.Content.ReadFromJsonAsync<List<Student>>();
               }

               // Optionally: handle error response for debugging or logging
               var error = await response.Content.ReadAsStringAsync();
               Console.WriteLine($"Error listing student: {error}");

               return null; // Return null if something failed
           }*/
        /*     public async Task<List<Student>> GetAllStudentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Student/All-Students");

                if (response.IsSuccessStatusCode)
                {
                    var students = await response.Content.ReadFromJsonAsync<List<Student>>();
                    return students ?? new List<Student>(); // Handle null case gracefully
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Failed to fetch students: {response.StatusCode} - {error}");
                    return new List<Student>();
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP request failed: {ex.Message}");
                return new List<Student>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error fetching students: {ex.Message}");
                return new List<Student>();
            }
                }*/


        public async Task<Student> GetStudentByIdAsync(int studentId)
        {
            var singleStudent = await _httpClient.GetAsync("api/Student/Single-Student");
            var response = await singleStudent.Content.ReadFromJsonAsync<Student>();

            return response;
        }

        public async Task<Student> UpdateStudentAsync(Student student)
        {
            var updateStudent = await _httpClient.PostAsJsonAsync("api/Student/Update-Student", student);
            var response = await updateStudent.Content.ReadFromJsonAsync<Student>();

            return response;
        }
    }
}
