
using StudentModel = CollegeAdministrationAPI.Models.Student;
using CollegeAdministrationAPI.Repositories.Student;

namespace CollegeAdministrationAPI.Services.Student
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository studentRepository;

        public StudentService(IStudentRepository _studentRepository)
        {
            studentRepository = _studentRepository;
        }

        public async Task<IEnumerable<StudentModel>> GetAll()
        {
            return await studentRepository.GetAllAsync();
        }

        public async Task<StudentModel?> GetById(int id)
        {
            return await studentRepository.GetByIdAsync(id);
        }

        public async Task<StudentModel> Create(StudentModel student)
        {
            return await studentRepository.CreateAsync(student);
        }

        public async Task<bool> Update(int id, StudentModel student)
        {
            var existingStudent = await studentRepository.GetByIdAsync(id);

            if (existingStudent == null)
            {
                return false;
            }

            existingStudent.StudentName = student.StudentName;
            existingStudent.Email = student.Email;
            existingStudent.DateOfBirth = student.DateOfBirth;
            existingStudent.DepartmentId = student.DepartmentId;

            return await studentRepository.UpdateAsync(existingStudent);
        }

        public async Task<bool> Delete(int id)
        {
            var student = await studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return false;
            }

            return await studentRepository.DeleteAsync(id);
        }
    }
}
