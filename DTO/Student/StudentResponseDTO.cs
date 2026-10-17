namespace CollegeAdministrationAPI.DTO.Student
{
    public class StudentResponseDTO
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public int DepartmentId { get; set; }
    }
}
