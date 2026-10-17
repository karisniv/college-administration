
using System.ComponentModel.DataAnnotations;

namespace CollegeAdministrationAPI.DTO.Student
{
    public class StudentRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public int DepartmentId { get; set; }
    }
}
