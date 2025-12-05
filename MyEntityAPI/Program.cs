using Microsoft.EntityFrameworkCore;
using MyEntityAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=produkty.db")); // SQLite база
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Создаем базу, если её нет
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles(); // для wwwroot
app.MapControllers();

// **Важно для Docker**: слушаем все интерфейсы
app.Urls.Add("http://0.0.0.0:5000");

app.Run();
