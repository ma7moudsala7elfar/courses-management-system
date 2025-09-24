using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC6.BLL.Services.Interfaces
{
    public interface IInstructorService
    {
        IEnumerable<SelectListItem> GetInstructorsSelectList();
    }
}
