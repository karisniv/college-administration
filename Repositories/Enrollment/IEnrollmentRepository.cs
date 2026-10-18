
using EnrollmentModel = CollegeAdministrationAPI.Models.Enrollment;

namespace CollegeAdministrationAPI.Repositories.Enrollment
{
    public interface IEnrollmentRepository
    {
        Task<IEnumerable<EnrollmentModel>> GetAllAsync();

        Task<EnrollmentModel?> GetByIdAsync(int id);

        Task<EnrollmentModel> CreateAsync(EnrollmentModel enrollment);

        Task<bool> UpdateAsync(EnrollmentModel enrollment);

        Task<bool> DeleteAsync(int id);
    }
}
