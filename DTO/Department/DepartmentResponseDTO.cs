namespace CollegeAdministrationAPI.DTO.Department
{
    public class DepartmentResponseDTO
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}