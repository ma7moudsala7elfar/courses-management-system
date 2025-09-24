using Microsoft.EntityFrameworkCore;
using MVC6.DAL.Models;
using MVC6.DAL.Models.Data;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.DAL.Repositories
{
    public class SessionRepo : GenericRepo<Session>, ISessionRepo
    {
        private readonly AppDbContext context;

        public SessionRepo(AppDbContext context) : base(context)
        {
            this.context = context;
        }

        public IEnumerable<Session> GetAllWithCourse()
        {
            return context.Sessions
                          .Include(s => s.Course)
                          .ToList();
        }

        public Session? GetByIdWithCourse(int id)
        {
            return context.Sessions
                          .Include(s => s.Course)
                          .FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Session> GetByCourseId(int courseId)
        {
            return context.Sessions
                          .Where(s => s.CourseId == courseId)
                          .Include(s => s.Course)
                          .ToList();
        }

        public IEnumerable<Session> GetUpcomingSessions()
        {
            return context.Sessions
                          .Where(s => s.StartDate >= DateTime.Now)
                          .Include(s => s.Course)
                          .ToList();
        }
    }
}
