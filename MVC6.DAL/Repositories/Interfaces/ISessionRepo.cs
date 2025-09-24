using MVC6.DAL.Models;

namespace MVC6.DAL.Repositories.Interfaces
{
    public interface ISessionRepo : IGenericRepo<Session>
    {
        IEnumerable<Session> GetAllWithCourse();
        IEnumerable<Session> GetByCourseId(int courseId);
        IEnumerable<Session> GetUpcomingSessions();
        Session? GetByIdWithCourse(int id);
    }
}
