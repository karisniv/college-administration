
using EnrollmentModel = CollegeAdministrationAPI.Models.Enrollment;

namespace CollegeAdministrationAPI.Services.Enrollment
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentModel>> GetAllAsync();

        Task<EnrollmentModel?> GetByIdAsync(int id);

        Task<EnrollmentModel> CreateAsync(EnrollmentModel enrollment);

        Task<bool> UpdateAsync(EnrollmentModel enrollment);

        Task<bool> DeleteAsync(int id);
    }
}
