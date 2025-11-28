// WorkOrderTracker.Shared/User.cs

namespace WorkOrderTracker.Shared
{
    public class User
    {
        public int Id { get; set; }

        // กำหนดค่าเริ่มต้นเป็น string.Empty หรือใช้ null!
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // ICollection ต้องถูก Initialize เป็น Empty List
        public ICollection<WorkOrder> CreatedWorkOrders { get; set; } = new List<WorkOrder>();
        public ICollection<WorkOrderUser> Assignments { get; set; } = new List<WorkOrderUser>();
    }
}