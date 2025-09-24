using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.CoursesVM;
using MVC6.DAL.Models;

namespace MVC6.BLL.Services.Interfaces
{
    public interface ICourseService
    {
        IEnumerable<Course> GetAll();
        PagedResultVM<CourseVM> GetAllPaged(string? courseName, Categories? courseCategory, int page, int pageSize);
        CourseDetailsVM? GetCourseDetails(int id);
        void Create(CreateCourseVM vm);
        void Update(UpdateCourseVM vm);
        void Delete(int id);
        bool IsCourseNameUnique(string name, int? excludeId = null);
        UpdateCourseVM? GetUpdateFormData(int id);

    }
}
