namespace WorkOrderTracker.Shared
{
    public class WorkOrder
    {
        public int Id { get; set; }

        // string?
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Status { get; set; } // เช่น "New", "In Progress"
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public int CreatedByUserId { get; set; }
        public User Creator { get; set; } = null!; // <--- แก้ไขตรงนี้

        public ICollection<WorkOrderUser> AssignedUsers { get; set; } = new List<WorkOrderUser>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}