using Microsoft.AspNetCore.Mvc;
using MVC6.DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.ViewModels.UsersVM
{
    public class BaseUserVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3-50 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        //[EmailAddress(ErrorMessage = "Invalid email format")] ده بيقبل حتى لو tasneem@na ف مهواش دقيق كفايه
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format")] // كده هيتاكد انه tasneem@gmail.com
        [Remote(action: "CheckIfEmailUnique", controller: "User", AdditionalFields = "Id", ErrorMessage = "Email already exists")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public UserRole? Role { get; set; }
    }
}
