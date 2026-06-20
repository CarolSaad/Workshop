using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Services;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin,Manager,User")]

    public class BorrowController : Controller
    {
        private readonly IBorrowService _borrowService;
        private readonly IBookService _bookService;
        private readonly IUserService _userService;

        public BorrowController(IBorrowService borrowService, IBookService bookService, IUserService userService)
        {
            _borrowService = borrowService;
            _bookService = bookService;
            _userService = userService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> AjexCall_GetByBookCategories(int CatId)
        {
            var result = await _bookService.GetBooksByCategory(CatId);
            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> AjexCall_GetUsersByBook(int bookId)
        {
            var borrows = await _borrowService.GetBorrowsByBookWithUsers(bookId);

            var users = borrows
                .Select(b => b.User)
                .GroupBy(u => u.Id)
                .Select(g => g.First())
                .Select(u => new {
                    u.Id,
                    u.UserName,
                    u.Email
                })
                .ToList();

            return Json(users);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BorrowDTO model)
        {
            if (ModelState.IsValid)
            {
                await _borrowService.CreateBorrow(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
