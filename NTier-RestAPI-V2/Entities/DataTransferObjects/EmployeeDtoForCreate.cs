
namespace Entities.DataTransferObjects
{ 
    public class EmployeeDtoForCreate
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal? Salary { get; set; }
        public string Email { get; set; }
        public int? DepartmentID { get; set; }
        public int? JobID { get; set; }
    }
}