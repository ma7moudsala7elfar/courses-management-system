using Microsoft.AspNetCore.Mvc.Rendering;
using MVC6.DAL.Models;

namespace MVC6.DAL.Repositories.Interfaces
{
    public interface IInstructorRepo : IGenericRepo<Instructor>
    {
        IEnumerable<SelectListItem> GetInstructorsSelectList();
    }
}
