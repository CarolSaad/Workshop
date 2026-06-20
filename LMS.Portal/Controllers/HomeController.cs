using LMS.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin, User, Customer, HR, Manager")]

    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IUserService _userService;
        private readonly IBookCategoryService _bookCategoryService;

        public HomeController(IBookService bookService, IUserService userService, IBookCategoryService bookCategoryService)
        {
            _bookService = bookService;
            _userService = userService;
            _bookCategoryService = bookCategoryService;
        }
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooks();
            var highestRating = books.Max(b => b.Rate);
            ViewBag.HighestRating = highestRating;

            var numberOfBooks = books
                                  .Where(b => b.IsActive)
                                  .Count();
            ViewBag.NumberOfBooks = numberOfBooks;

            var numberOfUsers = _userService.GetAllUsers()
                                  .Where(b => b.IsActive)
                                  .Count();
            ViewBag.NumberOfUsers = numberOfUsers;

            var numberOfCategories = (await _bookCategoryService.GetAllCategories())
                                     .Count(b => b.IsActive);
            ViewBag.NumberOfCategories = numberOfCategories;

            return View(books);
        }
    }
}
