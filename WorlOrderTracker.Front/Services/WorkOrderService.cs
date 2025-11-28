// WorkOrderTracker.Front/Services/WorkOrderService.cs
using WorkOrderTracker.Shared;
using System.Net.Http.Json;

namespace WorkOrderTracker.Front.Services
{
    public class WorkOrderService : IWorkOrderService
    {
        private readonly HttpClient _httpClient;

        public WorkOrderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // R - Read All (WorkOrders)
        public async Task<List<WorkOrder>?> GetWorkOrdersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<WorkOrder>>("api/WorkOrders");
        }

        // R - Read Single
        public async Task<WorkOrder?> GetWorkOrderAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<WorkOrder>($"api/WorkOrders/{id}");
        }

        // C - Create
        public async Task<bool> CreateWorkOrderAsync(WorkOrder workOrder)
        {
            var response = await _httpClient.PostAsJsonAsync("api/WorkOrders", workOrder);
            return response.IsSuccessStatusCode;
        }

        // U - Update
        public async Task<bool> UpdateWorkOrderAsync(WorkOrder workOrder)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/WorkOrders/{workOrder.Id}", workOrder);
            return response.IsSuccessStatusCode;
        }

        // D - Delete
        public async Task<bool> DeleteWorkOrderAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/WorkOrders/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}