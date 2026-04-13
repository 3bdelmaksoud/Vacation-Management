using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vacation_Management.Models
{
    public class VacationPlan
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Vacation Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}")]
        public DateTime? VacationDate { get; set; }

        [ForeignKey("RequestVacationId")]
        public int RequestVacationId { get; set; }

        public RequestVacation? RequestVacation { get; set; }


    }
}
