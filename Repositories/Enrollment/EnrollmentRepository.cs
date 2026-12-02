
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;
using EnrollmentModel = CollegeAdministrationAPI.Models.Enrollment;

namespace CollegeAdministrationAPI.Repositories.Enrollment
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly CollegeDbContext _context;

        public EnrollmentRepository(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EnrollmentModel>> GetAllAsync()
        {
            return await _context.Enrollments
    .Include(e => e.Student)
    .ToListAsync();
        }

        public async Task<EnrollmentModel?> GetByIdAsync(int id)
        {
            return await _context.Enrollments
        .Include(e => e.Student)
         .FirstOrDefaultAsync(e => e.EnrollmentId == id);
        }

        public async Task<EnrollmentModel> CreateAsync(EnrollmentModel enrollment)
        {
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<bool> UpdateAsync(EnrollmentModel enrollment)
        {
            var existingEnrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == enrollment.EnrollmentId);

            if (existingEnrollment == null)
            {
                return false;
            }

            existingEnrollment.StudentId = enrollment.StudentId;
            existingEnrollment.CourseId = enrollment.CourseId;
            existingEnrollment.EnrollmentDate = enrollment.EnrollmentDate;
            existingEnrollment.Status = enrollment.Status;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);

            if (enrollment == null)
                return false;

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
