using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.GradesVM;
using MVC6.DAL.Models;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.BLL.Services
{
	public class GradeService : IGradeService
	{
		private readonly IUnitOfWork unitOfWork;

		public GradeService(IUnitOfWork unitOfWork)
		{
			this.unitOfWork = unitOfWork;
		}

		public PagedResultVM<GradeVM> GetAllPaged(int? sessionId, int? traineeId, int page, int pageSize)
		{
			var query = unitOfWork.Grades.GetAll().AsQueryable();
			if (sessionId.HasValue)
				query = query.Where(g => g.SessionId == sessionId.Value);
			if (traineeId.HasValue)
				query = query.Where(g => g.TraineeId == traineeId.Value);

			var items = query
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.Select(g => new GradeVM
				{
					Id = g.Id,
					Value = g.Value,
					SessionId = g.SessionId,
					TraineeId = g.TraineeId
				})
				.ToList();

			return new PagedResultVM<GradeVM>
			{
				Items = items,
				Page = page,
				PageSize = pageSize,
				TotalCount = query.Count()
			};
		}

		public GradeDetailsVM? GetDetails(int id)
		{
			var g = unitOfWork.Grades.GetById(id);
			if (g == null) return null;
			return new GradeDetailsVM
			{
				Id = g.Id,
				Value = g.Value,
				SessionId = g.SessionId,
				TraineeId = g.TraineeId
			};
		}

		public void Create(CreateGradeVM vm)
		{
			// guard: unique per (Session, Trainee)
			var existing = unitOfWork.Grades.GetAll().FirstOrDefault(x => x.SessionId == vm.SessionId && x.TraineeId == vm.TraineeId);
			if (existing != null) throw new InvalidOperationException("Grade already exists for this trainee in this session");

			var grade = new Grade
			{
				Value = vm.Value,
				SessionId = vm.SessionId!.Value,
				TraineeId = vm.TraineeId!.Value
			};
			unitOfWork.Grades.Add(grade);
			unitOfWork.Complete();
		}

		public void Update(UpdateGradeVM vm)
		{
			var grade = unitOfWork.Grades.GetById(vm.Id);
			if (grade == null) return;

			// ensure uniqueness if session or trainee changed
			var duplicate = unitOfWork.Grades.GetAll().Any(x => x.Id != vm.Id && x.SessionId == vm.SessionId && x.TraineeId == vm.TraineeId);
			if (duplicate) throw new InvalidOperationException("Grade already exists for this trainee in this session");

			grade.Value = vm.Value;
			grade.SessionId = vm.SessionId!.Value;
			grade.TraineeId = vm.TraineeId!.Value;
			unitOfWork.Grades.Update(grade);
			unitOfWork.Complete();
		}

		public void Delete(int id)
		{
			unitOfWork.Grades.Delete(id);
			unitOfWork.Complete();
		}
	}
}


