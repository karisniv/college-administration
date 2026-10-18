
using FacultyModel = CollegeAdministrationAPI.Models.Faculty;
using CollegeAdministrationAPI.Repositories.Faculty;

namespace CollegeAdministrationAPI.Services.Faculty
{
    public class FacultyService : IFacultyService
    {
        private readonly IFacultyRepository facultyRepository;

        public FacultyService(IFacultyRepository _facultyRepository)
        {
            facultyRepository = _facultyRepository;
        }

        public async Task<IEnumerable<FacultyModel>> GetAll()
        {
            return await facultyRepository.GetAllAsync();
        }

        public async Task<FacultyModel?> GetById(int id)
        {
            return await facultyRepository.GetByIdAsync(id);
        }

        public async Task<FacultyModel> Create(FacultyModel faculty)
        {
            return await facultyRepository.CreateAsync(faculty);
        }

        public async Task<bool> Update(int id, FacultyModel faculty)
        {
            var existingFaculty = await facultyRepository.GetByIdAsync(id);

            if (existingFaculty == null)
            {
                return false;
            }

            existingFaculty.FacultyName = faculty.FacultyName;
            existingFaculty.Email = faculty.Email;
            existingFaculty.Designation = faculty.Designation;
            existingFaculty.DepartmentId = faculty.DepartmentId;

            return await facultyRepository.UpdateAsync(existingFaculty);
        }

        public async Task<bool> Delete(int id)
        {
            var faculty = await facultyRepository.GetByIdAsync(id);

            if (faculty == null)
            {
                return false;
            }

            return await facultyRepository.DeleteAsync(id);
        }
    }
}
