
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;
using FacultyModel = CollegeAdministrationAPI.Models.Faculty;

namespace CollegeAdministrationAPI.Repositories.Faculty
{
    public class FacultyRepository : IFacultyRepository
    {
        private readonly CollegeDbContext _context;

        public FacultyRepository(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FacultyModel>> GetAllAsync()
        {
            return await _context.FacultyMembers.ToListAsync();
        }

        public async Task<FacultyModel?> GetByIdAsync(int id)
        {
            return await _context.FacultyMembers
                .FirstOrDefaultAsync(f => f.FacultyId == id);
        }

        public async Task<FacultyModel> CreateAsync(FacultyModel faculty)
        {
            await _context.FacultyMembers.AddAsync(faculty);
            await _context.SaveChangesAsync();

            return faculty;
        }

        public async Task<bool> UpdateAsync(FacultyModel faculty)
        {
            var existingFaculty = await _context.FacultyMembers
                .FirstOrDefaultAsync(f => f.FacultyId == faculty.FacultyId);

            if (existingFaculty == null)
            {
                return false;
            }

            existingFaculty.FacultyName = faculty.FacultyName;
            existingFaculty.Email = faculty.Email;
            existingFaculty.Designation = faculty.Designation;
            existingFaculty.DepartmentId = faculty.DepartmentId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var faculty = await _context.FacultyMembers
                .FirstOrDefaultAsync(f => f.FacultyId == id);

            if (faculty == null)
            {
                return false;
            }

            _context.FacultyMembers.Remove(faculty);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
