
namespace Entities.DataTransferObjects
{
    public class JobDto
    {
        public int? JobID { get; set; }
        public string? JobTitle { get; set; }
        public int? DepartmentID { get; set; }
        public string? CreatedAt { get; set; }
    }
}