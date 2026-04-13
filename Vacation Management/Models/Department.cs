using System.ComponentModel.DataAnnotations;

namespace Vacation_Management.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        
        [Display(Name = "Department Name")]
        [StringLength(150)]
        public string Name { get; set; }= String.Empty;

        public string? Description { get; set; }
    }
}
