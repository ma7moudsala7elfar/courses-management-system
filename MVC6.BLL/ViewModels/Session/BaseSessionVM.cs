using MVC6.BLL.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.ViewModels.Session
{
    public class BaseSessionVM
    {
        [Required]
        [FutureDate]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }


        [Required]
        [Display(Name = "End Date")]
        [DateGreaterThan("StartDate")]
        public DateTime EndDate { get; set; }


        [Required]
        [Display(Name = "Course")]
        public int CourseId { get; set; }


    }
}
