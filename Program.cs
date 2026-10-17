using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;
using CollegeAdministrationAPI.Repositories.Department;
using CollegeAdministrationAPI.Services.Department;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddDbContext<CollegeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CollegeDb")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
