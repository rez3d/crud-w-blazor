using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkOrderTracker.Api.Data;
using WorkOrderTracker.Shared;

namespace WorkOrderTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkOrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkOrdersController(AppDbContext context)
        {
            _context = context;
        }

        // Helper Method: สำหรับดึง WorkOrder พร้อมข้อมูลที่เชื่อมโยง (สำคัญมาก)
        private IQueryable<WorkOrder> GetWorkOrdersWithIncludes()
        {
            return _context.WorkOrders
                .Include(wo => wo.Creator) // ดึงข้อมูลผู้สร้าง (One-to-One)
                .Include(wo => wo.AssignedUsers) // ดึงตาราง WorkOrderUser กลาง
                    .ThenInclude(wu => wu.User) // ดึงข้อมูล User จริงจากตารางกลาง (Many-to-Many)
                .Include(wo => wo.Comments)
                    .ThenInclude(c => c.Commenter); // ดึง User ที่ Comment
        }

        // -------------------------------------------------------------------
        // R - READ (ALL): GET /api/WorkOrders
        // -------------------------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkOrder>>> GetWorkOrders()
        {
            // ใช้ Helper Method เพื่อ Eager Loading ข้อมูลทั้งหมด
            return await GetWorkOrdersWithIncludes().ToListAsync();
        }

        // -------------------------------------------------------------------
        // R - READ (SINGLE): GET /api/WorkOrders/{id}
        // -------------------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrder>> GetWorkOrder(int id)
        {
            var workOrder = await GetWorkOrdersWithIncludes()
                .FirstOrDefaultAsync(wo => wo.Id == id);

            if (workOrder == null)
            {
                return NotFound();
            }

            return workOrder;
        }

        // -------------------------------------------------------------------
        // C - CREATE: POST /api/WorkOrders
        // -------------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<WorkOrder>> PostWorkOrder(WorkOrder workOrder)
        {
            // 1. จัดการ AssignedUsers (Many-to-Many)
            if (workOrder.AssignedUsers != null && workOrder.AssignedUsers.Any())
            {
                var userIds = workOrder.AssignedUsers.Select(wu => wu.UserId).ToList();
                workOrder.AssignedUsers.Clear(); // ล้างชั่วคราวเพื่อรอการสร้าง Object ที่ถูกต้อง

                foreach (var userId in userIds)
                {
                    // ต้องสร้าง WorkOrderUser object ใหม่
                    workOrder.AssignedUsers.Add(new WorkOrderUser
                    {
                        UserId = userId,
                        // WorkOrderId จะถูกกำหนดโดย EF Core เมื่อบันทึก
                        AssignedDate = DateTime.UtcNow
                    });
                }
            }

            // 2. เพิ่ม WorkOrder และบันทึก
            _context.WorkOrders.Add(workOrder);
            await _context.SaveChangesAsync();

            // 3. ดึงข้อมูล WorkOrder ที่ถูกสร้างใหม่พร้อม Includes กลับไป
            var createdOrder = await GetWorkOrder(workOrder.Id);
            return CreatedAtAction(nameof(GetWorkOrder), new { id = workOrder.Id }, createdOrder.Value);
        }

        // -------------------------------------------------------------------
        // U - UPDATE: PUT /api/WorkOrders/{id}
        // *รองรับการอัปเดต WorkOrder หลัก และการจัดการ Many-to-Many แบบง่าย*
        // -------------------------------------------------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkOrder(int id, WorkOrder workOrder)
        {
            if (id != workOrder.Id)
            {
                return BadRequest();
            }

            // 1. อัปเดต WorkOrder Entity หลัก
            _context.Entry(workOrder).State = EntityState.Modified;

            // 2. จัดการ AssignedUsers (ลบของเดิมแล้วเพิ่มของใหม่ - วิธีง่าย)
            // ต้องดึง WorkOrder เดิมมาจัดการก่อน
            var existingWorkOrder = await _context.WorkOrders
                .Include(wo => wo.AssignedUsers)
                .FirstOrDefaultAsync(wo => wo.Id == id);

            if (existingWorkOrder == null) return NotFound();

            // ลบความเชื่อมโยง Many-to-Many เดิมทั้งหมด
            _context.WorkOrderUsers.RemoveRange(existingWorkOrder.AssignedUsers);

            // เพิ่มความเชื่อมโยงใหม่
            if (workOrder.AssignedUsers != null)
            {
                foreach (var newUserAssignment in workOrder.AssignedUsers)
                {
                    _context.WorkOrderUsers.Add(new WorkOrderUser
                    {
                        WorkOrderId = id,
                        UserId = newUserAssignment.UserId,
                        AssignedDate = DateTime.UtcNow
                    });
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.WorkOrders.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            // ตอบกลับด้วยสถานะ 204 No Content
            return NoContent();
        }

        // -------------------------------------------------------------------
        // D - DELETE: DELETE /api/WorkOrders/{id}
        // -------------------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkOrder(int id)
        {
            var workOrder = await _context.WorkOrders.FindAsync(id);
            if (workOrder == null)
            {
                return NotFound();
            }

            _context.WorkOrders.Remove(workOrder);

            // EF Core จะจัดการลบ WorkOrderUser และ Attachment ที่เกี่ยวข้องให้โดยอัตโนมัติ
            // เนื่องจากเราตั้งค่า OnDelete(DeleteBehavior.Cascade) ไว้
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}