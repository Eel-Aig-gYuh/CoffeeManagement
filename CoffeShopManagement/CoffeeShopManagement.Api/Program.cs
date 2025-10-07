using CoffeeShopManagement.Api;
using CoffeeShopManagement.Application.Services;
using CoffeeShopManagement.Infrastructure.Data;
using CoffeeShopManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

// khởi tạo builder: 
// mục đích: giúp cấu hình Services (DI container) và Middleware
var builder = WebApplication.CreateBuilder(args);

// cấu hình database context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 25)))
);

// đăng ký repository và service
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Nhúng mô hình RAG
builder.Services.AddHttpClient("RAG", client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:8001");
}); // Đăng ký IHttpClientFactory

builder.Services.AddEndpointsApiExplorer(); // cho phép quét Minimal API endpoints
builder.Services.AddSwaggerGen(); // tạo Swagger/OpenAPI docs

var app = builder.Build();

// tự động migrate khi khởi tạo
// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     db.Database.Migrate();  // Áp dụng tất cả migrations
// }

// Enable Swagger trong Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapProductEndpoints();
app.MapCategoryEndpoints();

app.Run();

