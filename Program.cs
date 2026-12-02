
using CollegeAdministrationAPI.Data;
using CollegeAdministrationAPI.Queries.Course;
using CollegeAdministrationAPI.Queries.Department;
using CollegeAdministrationAPI.Queries.Student;
using CollegeAdministrationAPI.Repositories.Course;
using CollegeAdministrationAPI.Repositories.Department;
using CollegeAdministrationAPI.Repositories.Enrollment;
using CollegeAdministrationAPI.Repositories.Faculty;
using CollegeAdministrationAPI.Repositories.Student;
using CollegeAdministrationAPI.Services.Course;
using CollegeAdministrationAPI.Services.Department;
using CollegeAdministrationAPI.Services.Enrollment;
using CollegeAdministrationAPI.Services.Faculty;
using CollegeAdministrationAPI.Services.Student;
using CollegeAdministrationAPI.Services.Auth;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()//store minimum level of info
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day)//Creates a new log file for each day.
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
//to unview in shell schema
//builder.Services.AddOpenApi(options =>
//{
//    options.AddOperationTransformer((operation, context, cancellationToken) =>
//    {
//        foreach (var response in operation.Responses.Values)
//        {
//            response.Content?.Clear();
//        }

//        return Task.CompletedTask;
//    });
//});

builder.Services.AddDbContext<CollegeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CollegeDb")));

builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();//dependency injections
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
builder.Services.AddScoped<CourseEnrollmentQuery>();

builder.Services.AddScoped<
    Microsoft.AspNetCore.Identity.IPasswordHasher<
        CollegeAdministrationAPI.Models.AppUser>,
    Microsoft.AspNetCore.Identity.PasswordHasher<
        CollegeAdministrationAPI.Models.AppUser>>();

builder.Services.AddScoped<IAuthService, AuthService>();

var jwtKey = builder.Configuration["Jwt:SigningKey"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Configure Jwt:SigningKey with a secret of at least 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],

                ValidateAudience = true,
                ValidAudience = builder.Configuration["Jwt:Audience"],

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();// these 2 targets the front end
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();