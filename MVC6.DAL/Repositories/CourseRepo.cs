using Microsoft.EntityFrameworkCore;
using MVC6.DAL.Models;
using MVC6.DAL.Models.Data;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.DAL.Repositories
{
    public class CourseRepo : GenericRepo<Course>, ICourseRepo
    {
        private readonly AppDbContext context;

        public CourseRepo(AppDbContext context) : base(context)
        {
            this.context = context;
        }

        public Course? GetCourseWithInsreuctorsById(int id)
        {
            return context.Courses.Include(c => c.Instructor).FirstOrDefault(c => c.Id == id);
        }

        public bool isCourseNameUnique(string name, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !context.Courses.Any(c => c.Name == name && c.Id != excludeId.Value);
            }
            return !context.Courses.Any(c => c.Name == name);
        }
    }
}