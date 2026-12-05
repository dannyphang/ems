using Microsoft.EntityFrameworkCore;
using EmployeeApi.Data;
using EmployeeApi.Middleware;
using EmployeeApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SQL Server is the default. Optional local fallback when no SQL Server is available:
//   Database__Provider=Sqlite dotnet run   (uses the "Sqlite" connection string, file ems.db)
var useSqlite = string.Equals(builder.Configuration["Database:Provider"], "Sqlite", StringComparison.OrdinalIgnoreCase);
builder.Services.AddDbContext<AppDbContext>(o =>
{
    if (useSqlite) o.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
    else o.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// Allow the Angular dev server to call this API
var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend",
    p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Apply pending EF Core migrations automatically in development
    // (SQLite: create the schema + seed data straight from the model, no migrations needed)
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;
    if (useSqlite) db.EnsureCreated(); else db.Migrate();
}

app.UseCors("Frontend");
app.MapControllers();
app.Run();
