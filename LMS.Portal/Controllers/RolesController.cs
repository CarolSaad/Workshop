using LMS.BLL.Models;
using LMS.BLL.Services;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin")]

    public class RolesController : Controller
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }
        public IActionResult Index()
        {
            var result = _roleService.GetAllRoles();
            return View(result);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ApplicationRole model)
        {
            if (ModelState.IsValid)
            {
                IdentityResult result = await _roleService.CreateRole(model);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                foreach(var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View(model);
        }

        public async Task<IActionResult> Update(string id)
        {
            var data = await _roleService.GetRoleBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ApplicationRole model)
        {
            if (ModelState.IsValid)
            {
                await _roleService.UpdateRole(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }
        public async Task<IActionResult> Delete(string id)
        {
            var data = await _roleService.GetRoleBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ApplicationRole model)
        {
            if (ModelState.IsValid)
            {
                model.IsActive = false;
                await _roleService.UpdateRole(model);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> AddOrRemoveUsers(string roleId)
        {
            var data = await _roleService.GetUserInRole(roleId);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrRemoveUsers(List<UserInRoleDTO> model  , string RoleId)
        {
            var result = await _roleService.AssignUserToRole(model, RoleId);
            if(result == null)
            {
               return RedirectToAction("Index");

            }
            else if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }
            foreach (var item in result.Errors)
            {
                ModelState.AddModelError("", item.Description);
            }
            return View(model);
        }

    }
}
