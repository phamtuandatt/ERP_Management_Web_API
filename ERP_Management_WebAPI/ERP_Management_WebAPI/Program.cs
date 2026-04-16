using ERP_Management_WebAPI.Data;
using ERP_Management_WebAPI.Services.ProjectServices;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- PHẦN 1: ĐĂNG KÝ SERVICES (DEPENDENCY INJECTION) ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Kết nối Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng ký Service của bạn
builder.Services.AddScoped<IProjectServices, ProjectServices>();

// --- Cấu hình CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
                                      //Mẹo chuyên nghiệp: Sau này khi Deploy lên môi trường Public thật, thay vì .AllowAnyOrigin(), bạn nên thay bằng .WithOrigins("https://your-domain.com") để chỉ cho phép chính xác trang web của bạn được gọi API, tránh việc người khác "dùng chùa" tài nguyên của bạn.
            policy.AllowAnyOrigin()   // Cho phép tất cả các nguồn (Origin) gọi vào
                  .AllowAnyMethod()   // Cho phép tất cả các phương thức (GET, POST, PUT, DELETE)
                  .AllowAnyHeader();  // Cho phép tất cả các Header
        });
});


var app = builder.Build();

// Đưa Swagger ra ngoài để luôn luôn có thể truy cập khi đang phát triển
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = "swagger"; // Đảm bảo dòng này là "swagger"
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// Kích hoạt CORS với chính sách đã khai báo ở trên
app.UseCors("AllowAll");

app.UseAuthorization();
app.MapControllers();

app.Run();