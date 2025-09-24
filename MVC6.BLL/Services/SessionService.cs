using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.Session;
using MVC6.DAL.Models;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.BLL.Services
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork unitOfWork;

        public SessionService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        
        public void Create(CreateSessionVM vm)
        {
            var session = new Session
            {
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                CourseId = vm.CourseId
            };

            unitOfWork.Sessions.Add(session);
            unitOfWork.Complete();
        }


        public void Delete(int id)
        {
            var session = unitOfWork.Sessions.GetById(id); 
            if (session == null) return;

            unitOfWork.Sessions.Delete(id);
            unitOfWork.Complete();
        }


        public IEnumerable<SessionVM> GetAll()
        {
            return unitOfWork.Sessions.GetAllWithCourse()
                .Select(s => new SessionVM
                {
                    Id = s.Id,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    CourseId = s.CourseId,
                    CourseTitle = s.Course?.Name
                });
        }


        public PagedResultVM<SessionVM> GetAllPaged(string? searchTitle, int page, int pageSize)
        {
            var sessions = string.IsNullOrWhiteSpace(searchTitle)
                ? GetAll()
                : SearchByCourseTitle(searchTitle);

            var pagedSessionVM = sessions
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            return new PagedResultVM<SessionVM>
            {
                Items = pagedSessionVM,
                Page = page,
                PageSize = pageSize,
                TotalCount = sessions.Count()
            };
        }


        public SessionDetailVM? GetSessionDetails(int id)
        {
            var session = unitOfWork.Sessions.GetByIdWithCourse(id);
            if (session == null) return null;

            return new SessionDetailVM
            {
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                CourseId = session.CourseId,
                CourseTitle = session.Course?.Name
            };
        }


        public UpdateSessionVM? GetUpdateFormData(int id)
        {
            var session = unitOfWork.Sessions.GetByIdWithCourse(id);
            if (session == null) return null;

            return new UpdateSessionVM
            {
                Id = session.Id,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                CourseId = (int)session.CourseId

            };
        }


        public IEnumerable<SessionVM> SearchByCourseTitle(string searchTitle)
        {
            return unitOfWork.Sessions.GetAllWithCourse()
                .Where(s => s.Course != null && s.Course.Name.Contains(searchTitle, StringComparison.OrdinalIgnoreCase))
                .Select(s => new SessionVM
                {
                    Id = s.Id,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    CourseId = s.CourseId,
                    CourseTitle = s.Course?.Name
                });
        }


        public void Update(UpdateSessionVM vm)
        {
            var session = unitOfWork.Sessions.GetById(vm.Id);
            if (session == null) return;

            session.StartDate = vm.StartDate;
            session.EndDate = vm.EndDate;
            session.CourseId = vm.CourseId;

            unitOfWork.Sessions.Update(session);
            unitOfWork.Complete();
        }
    }
}
