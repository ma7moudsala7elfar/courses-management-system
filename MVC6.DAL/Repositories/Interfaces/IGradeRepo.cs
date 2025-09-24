using MVC6.DAL.Models;

namespace MVC6.DAL.Repositories.Interfaces
{
	public interface IGradeRepo : IGenericRepo<Grade>
	{
		IEnumerable<Grade> GetPagedFiltered(int page, int pageSize, int? sessionId, int? traineeId);
		Grade? GetBySessionAndTrainee(int sessionId, int traineeId);
	}
}


