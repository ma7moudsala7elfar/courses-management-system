using System.ComponentModel.DataAnnotations;

namespace MVC6.DAL.Models
{
    public enum UserRole
    {
        Admin,
        Instructor,
        Trainee
    }
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
