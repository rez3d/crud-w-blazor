namespace WorkOrderTracker.Shared
{
    public class WorkOrderUser
    {
        public int WorkOrderId { get; set; }
        public WorkOrder WorkOrder { get; set; } = null!; // <--- แก้ไขตรงนี้

        public int UserId { get; set; }
        public User User { get; set; } = null!; // <--- แก้ไขตรงนี้

        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    }
}