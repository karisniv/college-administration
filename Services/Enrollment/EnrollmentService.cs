
using CollegeAdministrationAPI.Repositories.Enrollment;
using EnrollmentModel = CollegeAdministrationAPI.Models.Enrollment;

namespace CollegeAdministrationAPI.Services.Enrollment
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public async Task<IEnumerable<EnrollmentModel>> GetAllAsync()
        {
            return await _enrollmentRepository.GetAllAsync();
        }

        public async Task<EnrollmentModel?> GetByIdAsync(int id)
        {
            return await _enrollmentRepository.GetByIdAsync(id);
        }

        public async Task<EnrollmentModel> CreateAsync(EnrollmentModel enrollment)
        {
            return await _enrollmentRepository.CreateAsync(enrollment);
        }

        public async Task<bool> UpdateAsync(EnrollmentModel enrollment)
        {
            var existingEnrollment =
                await _enrollmentRepository.GetByIdAsync(enrollment.EnrollmentId);

            if (existingEnrollment == null)
                return false;
           // existingEnrollment.StudentName = enrollment.StudentName;
            existingEnrollment.StudentId = enrollment.StudentId;
            existingEnrollment.CourseId = enrollment.CourseId;
            existingEnrollment.EnrollmentDate = enrollment.EnrollmentDate;
            existingEnrollment.Status = enrollment.Status;

            return await _enrollmentRepository.UpdateAsync(existingEnrollment);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingEnrollment = await _enrollmentRepository.GetByIdAsync(id);

            if (existingEnrollment == null)
                return false;

            return await _enrollmentRepository.DeleteAsync(id);
        }
    }
}

