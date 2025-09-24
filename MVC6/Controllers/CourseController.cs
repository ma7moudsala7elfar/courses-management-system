using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels.CoursesVM;
using MVC6.DAL.Models;
using MVC6.UI.Configs;

namespace MVC6.UI.Controllers
{
    public class CourseController : Controller
    {
        private readonly IOptions<PageSettings> options;
        private readonly ICourseService courseService;
        private readonly IInstructorService instructorService;

        public CourseController(ICourseService courseService,IInstructorService instructorService,IOptions<PageSettings> options)
        {
            this.courseService = courseService;
            this.instructorService = instructorService;
            this.options = options;
        }

        public IActionResult GetAll(string? courseName, Categories? courseCategory, int page = 1, int pageSize = 1)
        {
            pageSize = options.Value.DefaultPageSize;
            ViewBag.AllCategories = Enum.GetValues(typeof(Categories)).Cast<Categories>().ToList();

            var result = courseService.GetAllPaged(courseName, courseCategory, page, pageSize);

            return View(result);
        }

        public IActionResult GetById(int id)
        {
            var courseDetails = courseService.GetCourseDetails(id);
            if (courseDetails == null)
                return NotFound($"No Course with id = {id}");

            return View(courseDetails);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Instructors = instructorService.GetInstructorsSelectList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateCourseVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = instructorService.GetInstructorsSelectList();
                return View(model);
            }

            courseService.Create(model);
            TempData["SuccessMessage"] = "Course created successfully";
            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            ViewBag.Instructors = instructorService.GetInstructorsSelectList();
            var course = courseService.GetUpdateFormData(id);
            if (course == null) return NotFound();

            return View(course);
        }

        [HttpPost]
        public IActionResult Update(UpdateCourseVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = instructorService.GetInstructorsSelectList();
                return View(model);
            }

            courseService.Update(model);
            TempData["SuccessMessage"] = "Course updated successfully";
            return RedirectToAction("GetAll");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var course = courseService.GetCourseDetails(id);
            if (course == null)
            {
                TempData["ErrorMessage"] = "Course not found";
                return RedirectToAction("GetAll");
            }

            courseService.Delete(id);
            TempData["SuccessMessage"] = "Course deleted successfully";
            return RedirectToAction("GetAll");
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckIfCourseNameUnique(string name, int id = 0)
        {
            bool isUnique = courseService.IsCourseNameUnique(name, id);
            return Json(isUnique);
        }
    }
}