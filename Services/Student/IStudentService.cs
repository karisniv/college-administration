
using StudentModel = CollegeAdministrationAPI.Models.Student;

namespace CollegeAdministrationAPI.Services.Student
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentModel>> GetAll();

        Task<StudentModel?> GetById(int id);

        Task<StudentModel> Create(StudentModel student);

        Task<bool> Update(int id, StudentModel student);

        Task<bool> Delete(int id);
    }
}
