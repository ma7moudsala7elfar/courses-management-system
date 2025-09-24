using Microsoft.AspNetCore.Mvc;
using MVC6.BLL.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.ViewModels.CoursesVM
{
    public class CreateCourseVM : BaseCourseVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3-50 characters")]
        [NoNumbers(ErrorMessage = "Course name cannot contain numbers")]
        [Remote(action: "CheckIfCourseNameUnique", controller: "Course", AdditionalFields = "Id", ErrorMessage = "Course name already exists")]
        public string Name { get; set; } = string.Empty;
    }
}