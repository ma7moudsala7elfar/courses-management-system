using MVC6.DAL.Models;

namespace MVC6.DAL.Repositories.Interfaces
{
    public interface ICourseRepo : IGenericRepo<Course>
    {
        Course? GetCourseWithInsreuctorsById(int id);
        bool isCourseNameUnique(string name, int? excludeId = null);
    }
}