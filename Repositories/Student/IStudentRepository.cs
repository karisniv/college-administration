
using StudentModel = CollegeAdministrationAPI.Models.Student;

namespace CollegeAdministrationAPI.Repositories.Student
{
    public interface IStudentRepository
    {
        Task<IEnumerable<StudentModel>> GetAllAsync();

        Task<StudentModel?> GetByIdAsync(int id);

        Task<StudentModel> CreateAsync(StudentModel student);

        Task<bool> UpdateAsync(StudentModel student);

        Task<bool> DeleteAsync(int id);
    }
}
