using MVC6.DAL.Models;

namespace MVC6.BLL.ViewModels.UsersVM
{
    public class UserDetailsVM : UserVM
    {
        public string RoleName => Role.ToString();
    }
}
