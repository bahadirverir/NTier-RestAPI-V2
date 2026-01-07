using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models 
{ 
    public class Employee
    {
        [Key][Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeID { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(10,3)")]
        public decimal Salary { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; }

        public int? DepartmentID { get; set; }
        public int? JobID { get; set; }

        [ForeignKey(nameof(DepartmentID))]
        public Department Department { get; set; } 

        [ForeignKey(nameof(JobID))]
        public Job Job { get; set; }
    }
}
