using LMS.BLL.Models;
using LMS.BLL.Services;
using Identity = Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Authorization;

namespace LMS.Portal.Controllers
{

    public class AccountController : Controller
    {
        private readonly IUserManagementService _userManagementService;

        public AccountController(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
        }

        public IActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registration(RegistrationDTO model)
        {

            if (ModelState.IsValid)
            {
                Identity.IdentityResult result = await _userManagementService.RegisterUser(model);
                
                if (result.Succeeded)
                    return RedirectToAction("Login");


                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View(model);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            if (ModelState.IsValid)
            {
                Identity.SignInResult result = await _userManagementService.LoginUser(model);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");


                ModelState.AddModelError("", "invalid username or password");
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> LogOff()
        {
            await _userManagementService.LogOff();
            return RedirectToAction("Login");
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }

        public IActionResult ConfirmForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordDTO model)
        {
            if(ModelState.IsValid)
            {
                bool result = await _userManagementService.ForgetPasswordUser(model);

                if (result)
                    return RedirectToAction("ConfirmForgetPassword");


                ModelState.AddModelError("", "un registered account");
            }

            return View(model);
        }

        public IActionResult ResetPassword(string Email , string Token)
        {
            return View();
        }

        public IActionResult ConfirmResetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDTO model)
        {

            if (ModelState.IsValid)
            {
                IdentityResult result = await _userManagementService.ResetPasswordUser(model);

                if (result.Succeeded)
                    return RedirectToAction("ConfirmResetPassword");


                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }

            }

            return View(model);
        }

        public async Task<IActionResult> AccessDenied()
        {
            await LogOff();
            return RedirectToAction("Login");
        }
    }
}
