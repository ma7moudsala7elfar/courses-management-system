using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.GradesVM;

namespace MVC6.BLL.Services.Interfaces
{
	public interface IGradeService
	{
		PagedResultVM<GradeVM> GetAllPaged(int? sessionId, int? traineeId, int page, int pageSize);
		GradeDetailsVM? GetDetails(int id);
		void Create(CreateGradeVM vm);
		void Update(UpdateGradeVM vm);
		void Delete(int id);
	}
}
