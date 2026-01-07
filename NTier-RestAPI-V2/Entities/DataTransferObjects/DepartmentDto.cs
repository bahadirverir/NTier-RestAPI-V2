
namespace Entities.DataTransferObjects 
{ 
    public class DepartmentDto
    {
        public int? DepartmentID { get; set; }        
        public string? DepartmentName { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CreatedAt { get; set; }
    }
}