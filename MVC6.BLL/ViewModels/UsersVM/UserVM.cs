using MVC6.DAL.Models;
namespace MVC6.BLL.ViewModels.UsersVM
{
    public class UserVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }

    }
}