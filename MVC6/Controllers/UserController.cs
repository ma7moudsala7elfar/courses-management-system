using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels.UsersVM;
using MVC6.DAL.Models;
using MVC6.UI.Configs;
using System.ComponentModel.DataAnnotations;

namespace MVC6.UI.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService userService;
        private readonly IOptions<PageSettings> options;

        public UserController(IUserService userService, IOptions<PageSettings> options)
        {
            this.userService = userService;
            this.options = options;
        }


        public IActionResult GetAll(string? userName, UserRole? role, int page = 1)
        {
            int pageSize = options.Value.DefaultPageSize;

         
            ViewBag.AllRolesSelectList = new SelectList(
                Enum.GetValues(typeof(UserRole)).Cast<UserRole>(),
                selectedValue: role
            );

            ViewBag.CurrentUserName = userName;

            var result = userService.GetAllPaged(userName, role, page, pageSize);
            return View(result);
        }


        public IActionResult GetById(int id)
        {
            var userDetails = userService.GetUserDetails(id);
            if (userDetails == null) return NotFound($"No User with id = {id}");
            return View(userDetails);
        }


        [HttpGet]
        public IActionResult Create()
        {
            var model = new CreateUserVM();
            ViewBag.RolesSelectList = new SelectList(
                Enum.GetValues(typeof(UserRole)).Cast<UserRole>(),
                 selectedValue: model?.Role
            );
            return View(model);
        }


        [HttpPost]
        public IActionResult Create(CreateUserVM model)
        {
            if (!ModelState.IsValid)
            {
               
                ViewBag.RolesSelectList = new SelectList(
                    Enum.GetValues(typeof(UserRole)).Cast<UserRole>(),
                    selectedValue: model.Role
                );

                return View(model);
            }

            userService.Create(model);
            TempData["SuccessMessage"] = "User created successfully";
            return RedirectToAction("GetAll");
        }




        [HttpGet]
        public IActionResult Update(int id)
        {
            var model = userService.GetUpdateFormData(id);
            if (model == null) return NotFound();

            ViewBag.RolesSelectList = new SelectList(
                Enum.GetValues(typeof(UserRole)).Cast<UserRole>(),
                 selectedValue: model?.Role
            );

            return View(model);
        }


        [HttpPost]
        public IActionResult Update(UpdateUserVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RolesSelectList = new SelectList(
                    Enum.GetValues(typeof(UserRole)).Cast<UserRole>(),
                    selectedValue: model.Role
                );

                return View(model);
            }

            userService.Update(model);
            TempData["SuccessMessage"] = "User updated successfully";
            return RedirectToAction("GetAll");
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var user = userService.GetUserDetails(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found";
                return RedirectToAction("GetAll");
            }

            userService.Delete(id);
            TempData["SuccessMessage"] = "User deleted successfully";
            return RedirectToAction("GetAll");
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckIfEmailUnique(string email, int id = 0)
        {
            bool isUnique = userService.IsEmailUnique(email, id);
            return Json(isUnique);
        }
    }
}
