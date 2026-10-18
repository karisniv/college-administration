
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;
using CollegeAdministrationAPI.Repositories.Department;
using CollegeAdministrationAPI.Services.Department;
using CollegeAdministrationAPI.Repositories.Student;
using CollegeAdministrationAPI.Services.Student;
using CollegeAdministrationAPI.Repositories.Faculty;
using CollegeAdministrationAPI.Services.Faculty;
using CollegeAdministrationAPI.Repositories.Course;
using CollegeAdministrationAPI.Services.Course;
using CollegeAdministrationAPI.Repositories.Enrollment;
using CollegeAdministrationAPI.Services.Enrollment;
using CollegeAdministrationAPI.Queries.Student;
using CollegeAdministrationAPI.Queries.Department;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CollegeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CollegeDb")));

builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddScoped<IFacultyRepository, FacultyRepository>();
builder.Services.AddScoped<IFacultyService, FacultyService>();

builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ICourseService, CourseService>();

builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

builder.Services.AddScoped<StudentDepartmentQuery>();
builder.Services.AddScoped<DepartmentStudentCountQuery>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
