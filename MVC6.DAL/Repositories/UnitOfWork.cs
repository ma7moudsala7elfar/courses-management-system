using MVC6.DAL.Models.Data;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;
        private ICourseRepo? courses;
        private ISessionRepo? sessions;
        private IInstructorRepo? instructors;
        private IUserRepo? users;
        private IGradeRepo? grades;
        public UnitOfWork(AppDbContext context)
        {
            this.context = context;
        }
        public ICourseRepo Courses => courses ??= new CourseRepo(context);
        public ISessionRepo Sessions => sessions ??= new SessionRepo(context);
        public IInstructorRepo Instructors => instructors ??= new InstructorRepo(context);
        public IUserRepo Users => users ??= new UserRepo(context);
        public IGradeRepo Grades => grades ??= new GradeRepo(context);

        public void Complete()
        {
            context.SaveChanges();
        }
    }
}
