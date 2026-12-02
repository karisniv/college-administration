
using System.ComponentModel.DataAnnotations;

namespace CollegeAdministrationAPI.DTO.Enrollment
{
    public class EnrollmentRequestDTO
    {
        [Required]
        public int StudentId { get; set; }
        

        [Required]
        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active";
    }
}
