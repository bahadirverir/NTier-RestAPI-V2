
namespace Entities.DataTransferObjects
{ 
    public class EmployeeDtoWithDetails
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Salary { get; set; }
        public string Email { get; set; }

        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }

        public int? JobID { get; set; }
        public string? JobTitle { get; set; }
    }
}
