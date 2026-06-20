using LMS.BLL.Services;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin")]

    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        public IActionResult Index()
        {
            var result = _userService.GetAllUsers();
            return View(result);
        }
        public async Task<IActionResult> Update(string id)
        {
            var data = await _userService.GetUserBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ApplicationUser model)
        {
            if (ModelState.IsValid)
            {
                await _userService.UpdateUser(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }
        public async Task<IActionResult> Delete(string id)
        {
            var data = await _userService.GetUserBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ApplicationUser model)
        {
            if (ModelState.IsValid)
            {
                model.IsActive = false;
                await _userService.UpdateUser(model);
            }
            return RedirectToAction("Index");
        }

    }
}
