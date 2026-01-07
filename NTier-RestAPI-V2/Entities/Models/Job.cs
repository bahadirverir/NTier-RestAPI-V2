using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models 
{ 
    public class Job
    {
        [Key][Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobID { get; set; }

        [Required]
        [StringLength(50)]
        public string JobTitle { get; set; }

        [Column(TypeName = "date")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? DepartmentID { get; set; } 

        [ForeignKey(nameof(DepartmentID))] 
        public Department Department { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
