using MVC6.BLL.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.ViewModels.CoursesVM
{
    public class UpdateCourseVM : BaseCourseVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3-50 characters")]
        [NoNumbers(ErrorMessage = "Course name cannot contain numbers")]
        public string? Name { get; set; }
    }
}