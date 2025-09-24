using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.Session;

namespace MVC6.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionVM> GetAll();
        public IEnumerable<SessionVM> SearchByCourseTitle(string searchTitle);
        PagedResultVM<SessionVM> GetAllPaged(string? searchTitle, int page, int pageSize);
        void Create(CreateSessionVM vm);
        void Update(UpdateSessionVM vm);
        void Delete(int id);
        UpdateSessionVM? GetUpdateFormData(int id);
        SessionDetailVM? GetSessionDetails(int id);

    }
}
