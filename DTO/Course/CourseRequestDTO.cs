
using System.ComponentModel.DataAnnotations;

namespace CollegeAdministrationAPI.DTO.Course
{
    public class CourseRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string CourseCode { get; set; } = string.Empty;

        [Range(1, 10)]
        public int Credits { get; set; }

        [Required]
        public int DepartmentId { get; set; }
    }
}
