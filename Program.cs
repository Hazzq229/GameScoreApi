using GameApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();              // Registrasi controller (MVC tanpa view)
builder.Services.AddEndpointsApiExplorer();     // Untuk OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
); // DI: AppDbContext menggunakan SQLite

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();  // Redirect HTTP -> HTTPS saat Development
app.UseAuthorization();     // Middleware otorisasi (siap untuk JWT nanti)
app.MapControllers();       // Pemetaan attribute routing controller

app.Run();
