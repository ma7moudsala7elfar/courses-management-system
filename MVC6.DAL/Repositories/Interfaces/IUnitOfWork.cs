namespace MVC6.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        ICourseRepo Courses { get; }
        ISessionRepo Sessions { get; }
        IInstructorRepo Instructors { get; }
        IUserRepo Users { get; }
        IGradeRepo Grades { get; }

        void Complete();

    }
}
