
using FacultyModel = CollegeAdministrationAPI.Models.Faculty;

namespace CollegeAdministrationAPI.Repositories.Faculty
{
    public interface IFacultyRepository
    {
        Task<IEnumerable<FacultyModel>> GetAllAsync();

        Task<FacultyModel?> GetByIdAsync(int id);

        Task<FacultyModel> CreateAsync(FacultyModel faculty);

        Task<bool> UpdateAsync(FacultyModel faculty);

        Task<bool> DeleteAsync(int id);
    }
}
