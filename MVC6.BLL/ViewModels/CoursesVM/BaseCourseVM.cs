using MVC6.BLL.CustomValidators;
using MVC6.DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.ViewModels.CoursesVM
{
    public class BaseCourseVM
    {

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public Categories Category { get; set; }

        [Required]
        public int InstructorId { get; set; }

    }
}
