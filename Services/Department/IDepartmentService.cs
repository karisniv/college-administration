
using DepartmentModel = CollegeAdministrationAPI.Models.Department;

namespace CollegeAdministrationAPI.Services.Department
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentModel>> GetAll();

        Task<DepartmentModel?> GetById(int id);

        Task<DepartmentModel> Create(DepartmentModel department);

        Task<bool> Update(int id, DepartmentModel department);

        Task<bool> Delete(int id);
    }
}
