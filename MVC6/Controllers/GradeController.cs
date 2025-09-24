using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels.GradesVM;
using MVC6.UI.Configs;

namespace MVC6.UI.Controllers
{
	public class GradeController : Controller
	{
		private readonly IGradeService gradeService;
		private readonly ISessionService sessionService;
		private readonly IUserService userService;
		private readonly IOptions<PageSettings> options;

		public GradeController(IGradeService gradeService, ISessionService sessionService, IUserService userService, IOptions<PageSettings> options)
		{
			this.gradeService = gradeService;
			this.sessionService = sessionService;
			this.userService = userService;
			this.options = options;
		}

		public IActionResult GetAll(int? sessionId, int? traineeId, int page = 1)
		{
			int pageSize = options.Value.DefaultPageSize;
			ViewBag.SessionsSelectList = new SelectList(sessionService.GetAll(), "Id", "CourseTitle", sessionId);
			ViewBag.TraineesSelectList = new SelectList(userService.GetAll().Where(u => u.Role == DAL.Models.UserRole.Trainee), "Id", "Name", traineeId);

			var result = gradeService.GetAllPaged(sessionId, traineeId, page, pageSize);
			return View(result);
		}

		public IActionResult GetById(int id)
		{
			var details = gradeService.GetDetails(id);
			if (details == null) return NotFound($"No Grade with id = {id}");
			return View(details);
		}

		[HttpGet]
		public IActionResult Create()
		{
			ViewBag.SessionsSelectList = new SelectList(sessionService.GetAll(), "Id", "CourseTitle");
			ViewBag.TraineesSelectList = new SelectList(userService.GetAll().Where(u => u.Role == DAL.Models.UserRole.Trainee), "Id", "Name");
			return View(new CreateGradeVM());
		}

		[HttpPost]
		public IActionResult Create(CreateGradeVM model)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.SessionsSelectList = new SelectList(sessionService.GetAll(), "Id", "CourseTitle", model.SessionId);
				ViewBag.TraineesSelectList = new SelectList(userService.GetAll().Where(u => u.Role == DAL.Models.UserRole.Trainee), "Id", "Name", model.TraineeId);
				return View(model);
			}

			try
			{
				gradeService.Create(model);
				TempData["SuccessMessage"] = "Grade created successfully";
				return RedirectToAction(nameof(GetAll));
			}
			catch (Exception ex)
			{
				TempData["ErrorMessage"] = ex.Message;
				ViewBag.SessionsSelectList = new SelectList(sessionService.GetAll(), "Id", "CourseTitle", model.SessionId);
				ViewBag.TraineesSelectList = new SelectList(userService.GetAll().Where(u => u.Role == DAL.Models.UserRole.Trainee), "Id", "Name", model.TraineeId);
				return View(model);
			}
		}

		[HttpGet]
		public IActionResult Update(int id)
		{
			var details = gradeService.GetDetails(id);
			if (details == null) return NotFound();
			var vm = new UpdateGradeVM { Id = details.Id, Value = details.Value, SessionId = details.SessionId, TraineeId = details.TraineeId };
			ViewBag.SessionsSelectList = new SelectList(sessionService.GetAll(), "Id", "CourseTitle", vm.SessionId);
			ViewBag.TraineesSelectList = new SelectList(userService.GetAll().Where(u => u.Role == DAL.Models.UserRole.Trainee), "Id", "Name", vm.TraineeId);
			return View(vm);
		}

		[HttpPost]
		public IActionResult Update(UpdateGradeVM model)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.SessionsSelectList = new SelectList(sessionService.GetAll(), "Id", "CourseTitle", model.SessionId);
				ViewBag.TraineesSelectList = new SelectList(userService.GetAll().Where(u => u.Role == DAL.Models.UserRole.Trainee), "Id", "Name", model.TraineeId);
				return View(model);
			}
			try
			{
				gradeService.Update(model);
				TempData["SuccessMessage"] = "Grade updated successfully";
				return RedirectToAction(nameof(GetAll));
			}
			catch (Exception ex)
			{
				TempData["ErrorMessage"] = ex.Message;
				ViewBag.SessionsSelectList = new SelectList(sessionService.GetAll(), "Id", "CourseTitle", model.SessionId);
				ViewBag.TraineesSelectList = new SelectList(userService.GetAll().Where(u => u.Role == DAL.Models.UserRole.Trainee), "Id", "Name", model.TraineeId);
				return View(model);
			}
		}

		[HttpPost]
		public IActionResult Delete(int id)
		{
			var details = gradeService.GetDetails(id);
			if (details == null)
			{
				TempData["ErrorMessage"] = "Grade not found";
				return RedirectToAction(nameof(GetAll));
			}
			gradeService.Delete(id);
			TempData["SuccessMessage"] = "Grade deleted successfully";
			return RedirectToAction(nameof(GetAll));
		}
	}
}


