// WorkOrderTracker.Front/Services/UserService.cs

using WorkOrderTracker.Shared;
using System.Net.Http.Json;

namespace WorkOrderTracker.Front.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // R - Read All
        public async Task<List<User>?> GetUsersAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<User>>("api/Users");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching users: {ex.Message}");
                return null;
            }
        }

        // R - Read Single
        public async Task<User?> GetUserAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<User>($"api/Users/{id}");
        }

        // C - Create (แก้ไข: เพื่ออ่าน User Object ที่ถูกสร้างกลับมา)
        public async Task<bool> CreateUserAsync(User user)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Users", user);

            if (response.IsSuccessStatusCode)
            {
                // ตรวจสอบสถานะ 201 Created
                try
                {
                    // พยายามอ่าน User Object ที่ถูกสร้างกลับมา (รวมถึง ID)
                    var createdUser = await response.Content.ReadFromJsonAsync<User>();
                    return createdUser != null;
                }
                catch (Exception ex)
                {
                    // ถ้า Deserialization ล้มเหลว แต่ API ตอบ 201 เราถือว่าสำเร็จ
                    Console.WriteLine($"Warning: Failed to read created user object. {ex.Message}");
                    return true;
                }
            }

            // ถ้าสถานะไม่สำเร็จ (เช่น 400 Bad Request, 500 Internal Error)
            return false;
        }

        // U - Update
        public async Task<bool> UpdateUserAsync(User user)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Users/{user.Id}", user);
            return response.IsSuccessStatusCode;
        }

        // D - Delete
        public async Task<bool> DeleteUserAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Users/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}