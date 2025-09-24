using Microsoft.AspNetCore.Mvc.Rendering;
using MVC6.DAL.Models;
using MVC6.DAL.Models.Data;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.DAL.Repositories
{
    public class InstructorRepo : GenericRepo<Instructor>, IInstructorRepo
    {
        private readonly AppDbContext context;
        public InstructorRepo(AppDbContext context) : base(context)
        {
            this.context = context;

        }

        public IEnumerable<SelectListItem> GetInstructorsSelectList()
        {
            return context.Instructors.Select(i => new SelectListItem(i.FirstName + " " + i.LastName, i.Id.ToString()));
        }
    }
}
