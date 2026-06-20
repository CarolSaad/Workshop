using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.IO;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin, User, Manager")]

    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IBookCategoryService _bookCategoryService;

        public BookController(IBookService bookService, IBookCategoryService bookCategoryService)
        {
            _bookService = bookService;
            _bookCategoryService = bookCategoryService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _bookService.GetAllBooks();
            return View(data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var data = await _bookService.GetBookBy(id);
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookDTO model)
        {
            if (ModelState.IsValid)
            {
                string fileName = await FileUploader.UploadAsync(model.Image, "photos");
                model.ImageName = fileName;

                await _bookService.CreateBook(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public async Task<IActionResult> Update(int id)
        {
            var data = await _bookService.GetBookBy(id);
            ViewBag.ListOfCategories = new SelectList(await _bookCategoryService.GetAllCategories(), "Id", "Name", data.CategoryId);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(BookDTO model)
        {
            if (ModelState.IsValid)
            {
                await _bookService.UpdateBook(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }



        public async Task<IActionResult> Delete(int id)
        {
            var data = await _bookService.GetBookBy(id);
            ViewBag.ListOfCategories = new SelectList(await _bookCategoryService.GetAllCategories(), "Id", "Name", data.CategoryId);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(BookDTO model)
        {
            await _bookService.DeleteBook(model);
            return RedirectToAction("Index");
        }

    }
}
