using Microsoft.AspNetCore.Mvc.Rendering;
using MVC6.DAL.Models;
namespace MVC6.DAL.Repositories.Interfaces
{
    public interface IUserRepo : IGenericRepo<User>
    {
        IEnumerable<SelectListItem> GetUsersSelectList();
        bool IsEmailUnique(string email, int? excludeId = null);
        IEnumerable<User> GetUsersByRole(UserRole? role);
        IEnumerable<User> SearchUsers(string searchTerm, UserRole? role);


    }
}
