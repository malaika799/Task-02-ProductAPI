using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// ADD SERVICES TO THE CONTAINER
// ============================================================

builder.Services.AddControllers();

// Swagger / OpenAPI (interactive API documentation + test UI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Product Management API",
        Version = "v1",
        Description = "Task 2 - Backend API Development | Malaika Shehzadi | DecodeLabs Full Stack Training"
    });
});

// Entity Framework Core - SQL Server connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS - allow any frontend (React/Angular/Postman/etc.) to call this API during development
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

// ============================================================
// CONFIGURE THE HTTP REQUEST PIPELINE
// ============================================================

// Swagger UI is enabled always (not just Development) so it's easy to demo/test.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Management API v1");
    options.RoutePrefix = string.Empty; // Swagger UI loads at the root URL "/"
});

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
