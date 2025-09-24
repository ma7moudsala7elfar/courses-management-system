using Microsoft.EntityFrameworkCore;
using MVC6.DAL.Models;
using MVC6.DAL.Models.Data;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.DAL.Repositories
{
	public class GradeRepo : GenericRepo<Grade>, IGradeRepo
	{
		private readonly AppDbContext context;

		public GradeRepo(AppDbContext context) : base(context)
		{
			this.context = context;
		}

		public IEnumerable<Grade> GetPagedFiltered(int page, int pageSize, int? sessionId, int? traineeId)
		{
			var query = context.Grades.AsQueryable();
			if (sessionId.HasValue)
				query = query.Where(g => g.SessionId == sessionId.Value);
			if (traineeId.HasValue)
				query = query.Where(g => g.TraineeId == traineeId.Value);
			return query
				.Include(g => g.Session)
				.Include(g => g.Trainee)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToList();
		}

		public Grade? GetBySessionAndTrainee(int sessionId, int traineeId)
		{
			return context.Grades.FirstOrDefault(g => g.SessionId == sessionId && g.TraineeId == traineeId);
		}
	}
}


