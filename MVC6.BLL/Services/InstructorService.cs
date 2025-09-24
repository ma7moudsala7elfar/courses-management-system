using Microsoft.AspNetCore.Mvc.Rendering;
using MVC6.BLL.Services.Interfaces;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.BLL.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IUnitOfWork unitOfWork;
        public InstructorService(IUnitOfWork unitOfWork) {
            this.unitOfWork = unitOfWork;
        }
       public  IEnumerable<SelectListItem> GetInstructorsSelectList()
        {
            return unitOfWork.Instructors.GetInstructorsSelectList();
        }
    }
}
