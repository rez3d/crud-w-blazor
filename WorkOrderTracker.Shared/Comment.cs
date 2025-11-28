namespace WorkOrderTracker.Shared
{
    public class Comment
    {
        public int Id { get; set; }

        // string?
        public string? Content { get; set; }
        public DateTime CommentDate { get; set; } = DateTime.UtcNow;

        public int WorkOrderId { get; set; }

        // กำหนดเป็น null! หรือ string? ก็ได้ ถ้าเป็น string
        // แต่สำหรับ Navigation Properties ที่เป็น Required เรามักใช้ null! หรือกำหนดใน Constructor
        // เพื่อความง่ายในการใช้กับ EF Core ให้ใช้ !
        public WorkOrder WorkOrder { get; set; } = null!; // <--- แก้ไขตรงนี้

        public int CommentedByUserId { get; set; }
        public User Commenter { get; set; } = null!; // <--- แก้ไขตรงนี้
    }
}    