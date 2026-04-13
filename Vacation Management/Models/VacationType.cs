using System.ComponentModel.DataAnnotations;

namespace Vacation_Management.Models
{
    public class VacationType
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Vacation Name")]
        [StringLength(200)]
        public string VacationName { get; set; }= string.Empty;

        [Display(Name = "Vacation Color")]
        [StringLength(7)]
        public string BackgroundColor { get; set; }= string.Empty;

        [Display(Name = "Number of Days")]
        public int NumberDays { get; set; }
    }
}
