using Microsoft.AspNetCore.Mvc.Rendering;
using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.UsersVM;
using MVC6.DAL.Models;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<UserVM> GetAll()
        {
            return unitOfWork.Users.GetAll().Select(u => new UserVM
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role
            }).ToList();
        }

        public PagedResultVM<UserVM> GetAllPaged(string? name, UserRole? role, int page, int pageSize)
        {
            var users = unitOfWork.Users.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                users = users.Where(u => u.Name.ToLower().Contains(name.ToLower()));

            if (role.HasValue)
                users = users.Where(u => u.Role == role.Value);

            var pagedUsers = users
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserVM
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role
                })
                .ToList();

            return new PagedResultVM<UserVM>
            {
                Items = pagedUsers,
                Page = page,
                PageSize = pageSize,
                TotalCount = users.Count()
            };
        }

        public UserDetailsVM? GetUserDetails(int id)
        {
            var user = unitOfWork.Users.GetById(id);
            if (user == null) return null;

            return new UserDetailsVM
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }

        public void Create(CreateUserVM vm)
        {
            var user = new User
            {
                Name = vm.Name,
                Email = vm.Email,
                Role = (UserRole)vm.Role
            };

            unitOfWork.Users.Add(user);
            unitOfWork.Complete();
        }

        public void Update(UpdateUserVM vm)
        {
    
            var user = unitOfWork.Users.GetById(vm.Id);
            if (user == null) throw new Exception($"User with Id {vm.Id} not found");

            user.Name = vm.Name;
            user.Email = vm.Email;
            user.Role = (UserRole)vm.Role;

            unitOfWork.Complete();
        }

        public void Delete(int id)
        {
            unitOfWork.Users.Delete(id);
            unitOfWork.Complete();
        }

        public bool IsEmailUnique(string email, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !unitOfWork.Users.GetAll().Any(u => u.Email == email && u.Id != excludeId.Value);
            }
            return !unitOfWork.Users.GetAll().Any(u => u.Email == email);
        }

        public UpdateUserVM? GetUpdateFormData(int id)
        {
            var user = unitOfWork.Users.GetById(id);
            if (user == null) return null;

            return new UpdateUserVM
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }

        public IEnumerable<SelectListItem> GetUsersSelectList()
        {
            return unitOfWork.Users.GetUsersSelectList();
        }
    }
}
