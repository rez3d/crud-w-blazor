namespace WorkOrderTracker.Shared
{
    public class Attachment
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty; // URL หรือ Path ที่เก็บไฟล์

        public int WorkOrderId { get; set; }
        public WorkOrder WorkOrder { get; set; } = null!;
    }
}