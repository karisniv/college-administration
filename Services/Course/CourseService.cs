
using CollegeAdministrationAPI.Repositories.Course;
using CourseModel = CollegeAdministrationAPI.Models.Course;

namespace CollegeAdministrationAPI.Services.Course
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<IEnumerable<CourseModel>> GetAllAsync()
        {
            return await _courseRepository.GetAllAsync();
        }

        public async Task<CourseModel?> GetByIdAsync(int id)
        {
            return await _courseRepository.GetByIdAsync(id);
        }

        public async Task<CourseModel> CreateAsync(CourseModel course)
        {
            return await _courseRepository.CreateAsync(course);
        }

        public async Task<bool> UpdateAsync(CourseModel course)
        {
            var existingCourse = await _courseRepository.GetByIdAsync(course.CourseId);

            if (existingCourse == null)
                return false;

            existingCourse.CourseName = course.CourseName;
            existingCourse.CourseCode = course.CourseCode;
            existingCourse.Credits = course.Credits;
            existingCourse.DepartmentId = course.DepartmentId;

            return await _courseRepository.UpdateAsync(existingCourse);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingCourse = await _courseRepository.GetByIdAsync(id);

            if (existingCourse == null)
                return false;

            return await _courseRepository.DeleteAsync(id);
        }
    }
}
