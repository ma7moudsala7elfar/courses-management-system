using Microsoft.AspNetCore.Mvc.Rendering;
using MVC6.DAL.Models;
using MVC6.DAL.Models.Data;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.DAL.Repositories
{
    public class UserRepo : GenericRepo<User>, IUserRepo
    {
        private readonly AppDbContext context;
        public UserRepo(AppDbContext context) : base(context) {

            this.context = context;
        }

        public IEnumerable<SelectListItem> GetUsersSelectList()
        {
            return context.Users.Select(u => new SelectListItem
            {
                Text = u.Name + " (" + u.Email + ")",
                Value = u.Id.ToString()
            }).ToList();
        }

        public bool IsEmailUnique(string email, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !context.Users.Any(u => u.Email == email && u.Id != excludeId.Value);
            }
            return !context.Users.Any(u => u.Email == email);
        }

        public IEnumerable<User> GetUsersByRole(UserRole? role)
        {
            var query = context.Users.AsQueryable();
            if (role.HasValue) query = query.Where(u => u.Role == role.Value);
            return query.ToList();
        }

        public IEnumerable<User> SearchUsers(string searchTerm, UserRole? role)
        {
            var query = context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u => u.Name.Contains(searchTerm));
            }


            if (role.HasValue)
            {
                query = query.Where(u => u.Role == role.Value);
            }

            return query.ToList();
        }

    }
}
