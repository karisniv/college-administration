
using CollegeAdministrationAPI.Models;
using DepartmentModel = CollegeAdministrationAPI.Models.Department;

namespace CollegeAdministrationAPI.Repositories.Department
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<DepartmentModel>> GetAllAsync();
        Task<DepartmentModel?> GetByIdAsync(int id);
        Task<DepartmentModel> CreateAsync(DepartmentModel department);
        Task<bool> UpdateAsync(DepartmentModel department);
        Task<bool> DeleteAsync(int id);
    }
}
