
using DepartmentModel = CollegeAdministrationAPI.Models.Department;
using CollegeAdministrationAPI.Repositories.Department;

namespace CollegeAdministrationAPI.Services.Department
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentService(IDepartmentRepository _departmentRepository)
        {
            departmentRepository = _departmentRepository;
        }

        public async Task<IEnumerable<DepartmentModel>> GetAll()
        {
            return await departmentRepository.GetAllAsync();
        }

        public async Task<DepartmentModel?> GetById(int id)
        {
            return await departmentRepository.GetByIdAsync(id);
        }
        //create
        public async Task<DepartmentModel> Create(DepartmentModel department)
        {
            return await departmentRepository.CreateAsync(department);
        }
        //update
        public async Task<bool> Update(int id, DepartmentModel department)
        {
            var existingDepartment = await departmentRepository.GetByIdAsync(id);

            if (existingDepartment == null)
            {
                return false;
            }

            existingDepartment.DepartmentName = department.DepartmentName;
            existingDepartment.Description = department.Description;

            return await departmentRepository.UpdateAsync(existingDepartment);
        }
        //delete
        public async Task<bool> Delete(int id)
        {
            var department = await departmentRepository.GetByIdAsync(id);

            if (department == null)
            {
                return false;
            }

            return await departmentRepository.DeleteAsync(id);
        }
    }
}
