using Microsoft.EntityFrameworkCore;
using WorkOrderTracker.Shared; // ต้องอ้างอิงถึง Shared Project

namespace WorkOrderTracker.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // กำหนดตาราง (DbSet)
        public DbSet<User> Users { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<WorkOrderUser> WorkOrderUsers { get; set; }
        public DbSet<Attachment> Attachments { get; set; } // เพิ่มเมื่อสร้าง Model แล้ว

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- 1. กำหนดความสัมพันธ์ Many-to-Many (WorkOrderUser) ---
            modelBuilder.Entity<WorkOrderUser>()
                .HasKey(wu => new { wu.WorkOrderId, wu.UserId }); // กำหนด Composite Primary Key

            // กำหนดความสัมพันธ์ระหว่าง WorkOrderUser และ WorkOrder
            modelBuilder.Entity<WorkOrderUser>()
                .HasOne(wu => wu.WorkOrder)
                .WithMany(wo => wo.AssignedUsers)
                .HasForeignKey(wu => wu.WorkOrderId);

            // กำหนดความสัมพันธ์ระหว่าง WorkOrderUser และ User
            modelBuilder.Entity<WorkOrderUser>()
                .HasOne(wu => wu.User)
                .WithMany(u => u.Assignments)
                .HasForeignKey(wu => wu.UserId);

            // --- 2. กำหนดความสัมพันธ์ One-to-Many และพฤติกรรมการลบ (OnDelete) ---

            // WorkOrder (Creator)
            modelBuilder.Entity<WorkOrder>()
                .HasOne(wo => wo.Creator)
                .WithMany(u => u.CreatedWorkOrders)
                .HasForeignKey(wo => wo.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict); // ป้องกันการลบ User ถ้ายังมี WorkOrder อยู่

            // Comment (Commenter)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Commenter)
                .WithMany() // ไม่จำเป็นต้องมี Navigation Property กลับจาก User ไป Comment
                .HasForeignKey(c => c.CommentedByUserId)
                .OnDelete(DeleteBehavior.Restrict); // ป้องกันการลบ User ถ้ายังมี Comment อยู่


            // --- 3. กำหนดความสัมพันธ์ One-to-Many (Attachment) ---
            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.WorkOrder)
                .WithMany(wo => wo.Attachments)
                .HasForeignKey(a => a.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade); // เมื่อลบ WorkOrder ให้ลบ Attachment ที่เกี่ยวข้องด้วย

            base.OnModelCreating(modelBuilder);
        }
    }
}