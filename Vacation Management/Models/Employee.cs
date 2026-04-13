using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vacation_Management.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Employee Name")]
        [StringLength(200)]
        public string Name { get; set; }=string.Empty;

        [Display(Name = "Vacation Balance")]
        [Range(1,31)]
        public int VacationBalance { get; set; }

        [Display(Name = "Department")]
        [ForeignKey("DepartmentId")]
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}
