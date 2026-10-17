
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;
using StudentModel = CollegeAdministrationAPI.Models.Student;

namespace CollegeAdministrationAPI.Repositories.Student
{
    public class StudentRepository : IStudentRepository
    {
        private readonly CollegeDbContext _context;

        public StudentRepository(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentModel>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<StudentModel?> GetByIdAsync(int id)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task<StudentModel> CreateAsync(StudentModel student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }

        public async Task<bool> UpdateAsync(StudentModel student)
        {
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == student.StudentId);

            if (existingStudent == null)
            {
                return false;
            }

            existingStudent.StudentName = student.StudentName;
            existingStudent.Email = student.Email;
            existingStudent.DateOfBirth = student.DateOfBirth;
            existingStudent.DepartmentId = student.DepartmentId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return false;
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
