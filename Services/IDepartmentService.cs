
using CollegeAdministrationAPI.Models;

namespace CollegeAdministrationAPI.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAll();
        Task<Department?> GetById(int id);
        Task<Department> Create(Department department);

        Task<bool> Update(int id, Department department);
        Task<bool> Delete(int id);
    }
}
