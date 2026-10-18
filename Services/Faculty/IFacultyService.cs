
using FacultyModel = CollegeAdministrationAPI.Models.Faculty;

namespace CollegeAdministrationAPI.Services.Faculty
{
    public interface IFacultyService
    {
        Task<IEnumerable<FacultyModel>> GetAll();

        Task<FacultyModel?> GetById(int id);

        Task<FacultyModel> Create(FacultyModel faculty);

        Task<bool> Update(int id, FacultyModel faculty);

        Task<bool> Delete(int id);
    }
}
