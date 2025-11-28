using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkOrderTracker.Api.Data;
using WorkOrderTracker.Shared;

namespace WorkOrderTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Constructor: รับ AppDbContext ผ่าน Dependency Injection
        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // -------------------------------------------------------------------
        // C - CREATE: POST /api/Users
        // -------------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            // ตรวจสอบว่าผู้ใช้กำลังพยายามสร้าง User ที่ไม่มีข้อมูลจำเป็นหรือไม่
            if (string.IsNullOrEmpty(user.FirstName) || string.IsNullOrEmpty(user.Email))
            {
                return BadRequest("First Name and Email are required.");
            }

            // 1. เพิ่ม User เข้าสู่ Memory ของ DbContext
            _context.Users.Add(user);

            try
            {
                // 2. บันทึกการเปลี่ยนแปลงลงใน PostgreSQL
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // จัดการข้อผิดพลาดที่ข้อมูลละเมิดข้อจำกัด (เช่น Email ซ้ำ, NOT NULL)
                return StatusCode(500, $"Database Error: Could not save user. {ex.Message}");
            }


            // 3. ตอบกลับด้วยสถานะ 201 Created และส่ง User object กลับไป
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        // -------------------------------------------------------------------
        // R - READ (ALL): GET /api/Users
        // -------------------------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            // ดึงข้อมูลผู้ใช้ทั้งหมดจาก PostgreSQL
            return await _context.Users.ToListAsync();
        }

        // -------------------------------------------------------------------
        // R - READ (SINGLE): GET /api/Users/{id}
        // -------------------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            // ค้นหา User ตาม Id
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                // ถ้าไม่พบ ให้ตอบกลับด้วยสถานะ 404 Not Found
                return NotFound();
            }

            return user;
        }

        // -------------------------------------------------------------------
        // U - UPDATE: PUT /api/Users/{id}
        // -------------------------------------------------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            // ตรวจสอบว่า Id ใน URL ตรงกับ Id ใน Object หรือไม่
            if (id != user.Id)
            {
                return BadRequest();
            }

            // บอก EF Core ว่า Object นี้ถูกแก้ไขแล้ว
            _context.Entry(user).State = EntityState.Modified;

            try
            {
                // บันทึกการเปลี่ยนแปลง
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Users.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // ตอบกลับด้วยสถานะ 204 No Content
            return NoContent();
        }

        // -------------------------------------------------------------------
        // D - DELETE: DELETE /api/Users/{id}
        // -------------------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // ลบ User ออกจาก Memory และบันทึก
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}