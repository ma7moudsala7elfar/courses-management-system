using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels.Session;
using MVC6.UI.Configs;

namespace MVC6.UI.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;
        private readonly ICourseService courseService;
        private readonly IOptions<PageSettings> options;

        public SessionController(ISessionService sessionService, ICourseService courseService, IOptions<PageSettings> options)
        {
            this.sessionService = sessionService;
            this.courseService = courseService;
            this.options = options;
        }

        public IActionResult GetAll(string? searchTitle, int page = 1, int pageSize = 5)
        {
            pageSize = options.Value.DefaultPageSize;
            var result = sessionService.GetAllPaged(searchTitle, page, pageSize);

            ViewBag.SearchTitle = searchTitle;
            return View(result);
        }

        public IActionResult GetById(int id)
        {
            var sessionDetails = sessionService.GetSessionDetails(id);
            if (sessionDetails == null)
                return NotFound($"No Session with id = {id}");

            return View(sessionDetails);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Courses = new SelectList(courseService.GetAll(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateSessionVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new SelectList(courseService.GetAll(), "Id", "Name", model.CourseId);
                return View(model);
            }

            sessionService.Create(model);
            TempData["SuccessMessage"] = "Session created successfully";
            return RedirectToAction(nameof(GetAll));
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var session = sessionService.GetUpdateFormData(id);
            if (session == null) return NotFound();

            ViewBag.Courses = new SelectList(courseService.GetAll(), "Id", "Name", session.CourseId);
            return View(session);
        }

        [HttpPost]
        public IActionResult Update(UpdateSessionVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new SelectList(courseService.GetAll(), "Id", "Name", model.CourseId);
                return View(model);
            }

            sessionService.Update(model);
            TempData["SuccessMessage"] = "Session updated successfully";
            return RedirectToAction(nameof(GetAll));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var session = sessionService.GetSessionDetails(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(GetAll));
            }

            sessionService.Delete(id);
            TempData["SuccessMessage"] = "Session deleted successfully";
            return RedirectToAction(nameof(GetAll));
        }
    }
}
