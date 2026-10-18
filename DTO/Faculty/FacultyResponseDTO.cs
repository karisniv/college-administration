
namespace CollegeAdministrationAPI.DTO.Faculty
{
    public class FacultyResponseDTO
    {
        public int FacultyId { get; set; }

        public string FacultyName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
    }
}
