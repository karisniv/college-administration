
using System.ComponentModel.DataAnnotations;

namespace CollegeAdministrationAPI.DTO.Faculty
{
    public class FacultyRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string FacultyName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Designation { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
    }
}
