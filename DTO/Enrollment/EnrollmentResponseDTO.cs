
namespace CollegeAdministrationAPI.DTO.Enrollment
{
    public class EnrollmentResponseDTO
    {
       // public int EnrollmentId { get; set; }

      //  public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
