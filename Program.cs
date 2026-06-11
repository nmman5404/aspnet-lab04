using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Options;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 1. Đăng ký Options Pattern (Đọc config từ appsettings.json)
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// 2. Đăng ký DbContext (Dùng SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Đăng ký Dependency Injection (Lifetime: Scoped)
builder.Services.AddScoped<ISupplyRepository, SupplyRepository>();
builder.Services.AddScoped<ISupplyService, SupplyService>();
builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

var app = builder.Build();

// 2. Cấu hình HTTP request pipeline (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Kích hoạt Middleware xử lý các file tĩnh (như CSS, JS, hình ảnh)
app.MapStaticAssets();

app.UseRouting();

app.UseAuthorization();

// 3. Thiết lập MVC routing định tuyến URL
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets(); // Tích hợp tối ưu hóa tài nguyên tĩnh với hệ thống route mặc định

app.Run();