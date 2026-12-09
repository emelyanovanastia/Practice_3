using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using ProductCategoryWebAPI.Data;
using ProductCategoryWebAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.MapPost("/api/auth/register", async (LoginRequest request, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) ||
        string.IsNullOrWhiteSpace(request.Password))
        return Results.BadRequest();

    var login = request.Username.Trim();

    if (await db.Users.AnyAsync(u => u.Login == login))
        return Results.Conflict();

    db.Users.Add(new User
    {
        Login = login,
        Password = request.Password,
        Role = "User"
    });

    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapPost("/api/auth/login", async (LoginRequest request, AppDbContext db) =>
{
    var login = request.Username?.Trim();
    var user = await db.Users.FirstOrDefaultAsync(u => u.Login == login);

    if (user is null || user.Password != request.Password)
        return Results.Unauthorized();

    return Results.Ok(new { Username = user.Login, user.Role });
});


//Проверка роли админа

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Users.Any(u => u.Login == "demo-admin"))
    {
        db.Users.Add(new User
        {
            Login = "demo-admin",
            Password = "admin-demo-123",
            Role = "Admin"
        });
        db.SaveChanges();
    }
}

app.Run();

record LoginRequest(string Username, string Password);
