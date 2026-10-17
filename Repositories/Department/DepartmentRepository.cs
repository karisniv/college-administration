
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;
using DepartmentModel = CollegeAdministrationAPI.Models.Department;

namespace CollegeAdministrationAPI.Repositories.Department
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly CollegeDbContext _context;

        public DepartmentRepository(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DepartmentModel>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<DepartmentModel?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == id);
        }
        //create
        public async Task<DepartmentModel> CreateAsync(DepartmentModel department)
        {
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();

            return department;
        }
        //update
        public async Task<bool> UpdateAsync(DepartmentModel department)
        {
            var existingDepartment = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == department.DepartmentId);

            if (existingDepartment == null)
            {
                return false;
            }

            existingDepartment.DepartmentName = department.DepartmentName;
            existingDepartment.Description = department.Description;

            await _context.SaveChangesAsync();

            return true;
        }
        //delete
        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
            {
                return false;
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
