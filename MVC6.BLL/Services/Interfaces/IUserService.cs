using Microsoft.AspNetCore.Mvc.Rendering;
using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.UsersVM;
using MVC6.DAL.Models;

namespace MVC6.BLL.Services.Interfaces
{
    public interface IUserService
    {
        IEnumerable<UserVM> GetAll();
        PagedResultVM<UserVM> GetAllPaged(string? name, UserRole? role, int page, int pageSize);
        UserDetailsVM? GetUserDetails(int id);
        void Create(CreateUserVM vm);
        void Update(UpdateUserVM vm);
        void Delete(int id);
        bool IsEmailUnique(string email, int? excludeId = null);
        UpdateUserVM? GetUpdateFormData(int id);
        IEnumerable<SelectListItem> GetUsersSelectList();
    }

}
