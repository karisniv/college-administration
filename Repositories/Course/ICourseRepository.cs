
using CourseModel = CollegeAdministrationAPI.Models.Course;

namespace CollegeAdministrationAPI.Repositories.Course
{
    public interface ICourseRepository
    {
        Task<IEnumerable<CourseModel>> GetAllAsync();

        Task<CourseModel?> GetByIdAsync(int id);

        Task<CourseModel> CreateAsync(CourseModel course);

        Task<bool> UpdateAsync(CourseModel course);

        Task<bool> DeleteAsync(int id);
    }
}
