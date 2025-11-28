// WorkOrderTracker.Front/Services/IUserService.cs
using WorkOrderTracker.Shared;

namespace WorkOrderTracker.Front.Services
{
    public interface IUserService
    {
        Task<List<User>?> GetUsersAsync();
        Task<User?> GetUserAsync(int id); // R - Read Single
        Task<bool> CreateUserAsync(User user); // C - Create
        Task<bool> UpdateUserAsync(User user); // U - Update
        Task<bool> DeleteUserAsync(int id); // D - Delete
    }
}