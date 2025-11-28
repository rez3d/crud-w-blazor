// WorkOrderTracker.Front/Services/IWorkOrderService.cs
using WorkOrderTracker.Shared;

namespace WorkOrderTracker.Front.Services
{
    public interface IWorkOrderService
    {
        Task<List<WorkOrder>?> GetWorkOrdersAsync();
        Task<WorkOrder?> GetWorkOrderAsync(int id);
        Task<bool> CreateWorkOrderAsync(WorkOrder workOrder);
        Task<bool> UpdateWorkOrderAsync(WorkOrder workOrder);
        Task<bool> DeleteWorkOrderAsync(int id);
    }
}