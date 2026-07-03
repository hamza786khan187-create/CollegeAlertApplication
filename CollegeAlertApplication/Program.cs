using CollegeAlertApplication.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi; // Swashbuckle 10.x moved OpenApiInfo etc. out of Microsoft.OpenApi.Models into this namespace

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register DbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "College Alert Application API",
        Version = "v1",
        Description = "API for managing users, events, categories, registrations, notifications and reminders"
    });
});

// CORS - allow all origins (adjust for production / Android app usage)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "College Alert Application API v1");
    c.RoutePrefix = string.Empty; // Swagger UI at root: http://localhost:PORT/
});

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
