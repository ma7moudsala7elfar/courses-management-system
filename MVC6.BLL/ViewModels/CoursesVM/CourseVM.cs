using MVC6.DAL.Models;

namespace MVC6.BLL.ViewModels.CoursesVM
{
    public class CourseVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Categories Category { get; set; }
        public int InstructorId { get; set; }
    }
}
