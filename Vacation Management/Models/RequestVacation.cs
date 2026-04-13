using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vacation_Management.Models
{
    public class RequestVacation
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Employee")]
        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }

        public Employee? Employee { get; set; }

        [DataType(DataType.Date)]
        public DateTime RequestDate { get; set; }

        [Display(Name = "Vacation Type")]

        [ForeignKey("VacationTypeId")]
        public int VacationTypeId { get; set; }

        public VacationType? VacationType { get; set; }


        [Display(Name = "Start Date")]

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }


        [Display(Name = "End Date")]

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public string? Comment { get; set; }

        public bool Approved { get; set; }

        public DateTime? DateApproved { get; set; }

        public List<VacationPlan> VacationPlanList { get; set; } = new List<VacationPlan>();
    }
}
