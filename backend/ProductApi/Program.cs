using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ตั้งค่าพอร์ตให้รันที่พอร์ต 5000 (HTTP เท่านั้น)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000); 
});

builder.Configuration.AddJsonFile("appsettings.Database.json", optional: true, reloadOnChange: true);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IUserService, UserDbService>();

vvar useDatabase = builder.Configuration.GetValue<bool>("UseDatabase");
if (useDatabase)
{
    // ระบบจะวิ่งมาทางนี้ และดึงข้อมูลจริงจาก ProductDbService ที่ต่อกับ SQL Server มาให้แอปมือถือใช้ครับ!
    builder.Services.AddScoped<IProductService, ProductDbService>();
}
else
{
    // ถ้าเป็น false มันจะดึงแค่ข้อมูลจำลองใน RAM
    builder.Services.AddSingleton<IProductService, ProductService>();
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// มีตัวแปร app เพียงตัวเดียวในไฟล์นี้ ห้ามประกาศซ้ำ
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProductApi v1");
    c.RoutePrefix = string.Empty; 
});

app.UseCors("AllowAngularApp");
app.UseAuthorization();
app.MapControllers();

app.Run();