
namespace Entities.DataTransferObjects
{ 
    public class EmployeeDto
    {
        public int? EmployeeID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public decimal? Salary { get; set; }
        public string? Email { get; set; }
        public int? DepartmentID { get; set; }
        public int? JobID { get; set; }
    }
}