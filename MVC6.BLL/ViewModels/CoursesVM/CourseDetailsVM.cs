using MVC6.DAL.Models;

namespace MVC6.BLL.ViewModels.CoursesVM
{
    public class CourseDetailsVM : CourseVM
    {
        public int Id { get; set; }
        public string instructorName { get; set; } = string.Empty;
        public Specialization? Specialization { get; set; }
    }
}
