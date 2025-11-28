using Microsoft.EntityFrameworkCore;
using WorkOrderTracker.Api.Data; // ต้องมี using นี้
using System.Text.Json.Serialization; // แนะนำให้เพิ่มเพื่อจัดการ Circular References ใน API

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// แก้ไข 1: เพิ่ม JsonOptions เพื่อจัดการความสัมพันธ์ที่ซับซ้อน (สำคัญสำหรับ WorkOrder)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // ป้องกันปัญหาการวนซ้ำเมื่อดึงข้อมูล WorkOrder พร้อม Creator, AssignedUsers, Comments
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// 1. เพิ่ม Swagger/OpenAPI (สำหรับการทดสอบ API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. ตั้งค่าการเชื่อมต่อ PostgreSQL และ EF Core (AppDbContext)
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // โปรดตรวจสอบว่าคุณติดตั้งแพ็กเกจ Npgsql.EntityFrameworkCore.PostgreSQL แล้ว
    options.UseNpgsql(connectionString);
});

// 3. ตั้งค่า CORS (สำคัญมากสำหรับ Blazor Frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient",
        policy =>
        {
            // แก้ไข 2: ต้องใช้ .WithOrigins เป็นเมธอดและมีพารามิเตอร์ที่ถูกต้อง
            // แก้ไข 3: AllowAnyHeader/AllowAnyMethod ต้องถูกเรียกใช้บน policy object
            policy.WithOrigins("https://localhost:7238", "https://localhost:7189") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

// 1. เปิดใช้ Swagger UI (เฉพาะในโหมด Development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 2. ใช้ CORS Middleware
app.UseCors("AllowBlazorClient");

app.UseAuthorization();

app.MapControllers();

app.Run();