using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{
    //[Authorize(Roles = "Admin, User, Manager")]

    public class BookController : BaseController
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        //Get All

        [HttpGet("/api/getallbooks/{pageNumber}/{pageSize}")]
        public async Task<IActionResult> Get(int pageNumber, int pageSize)
        {
            try
            {
                var data = await _bookService.GetAllBooks(pageNumber, pageSize);
                return Ok(ApiResponse<IEnumerable<BookDTO>>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Get By Id

        [HttpGet("/api/getbookbyid/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var data = await _bookService.GetBookBy(id);
                return Ok(ApiResponse<BookDTO>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Create

        [HttpPost("/api/createbook")]
        public async Task<IActionResult> Create([FromBody]BookDTO model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _bookService.CreateBook(model);
                    return Ok(ApiResponse<string>.Succeeded("Data Created and Saved"));
                }
                return Ok(ApiResponse<string>.Succeeded("Validation Exception"));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Update

        [HttpPut("/api/editbook")]
        public async Task<IActionResult> Put([FromBody] BookDTO model)
        {
            try
            {
                await _bookService.UpdateBook(model);
                return Ok(ApiResponse<string>.Succeeded("Data Updated and Saved"));
            }
            catch (Exception ex)
            {

                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Delete

        [HttpDelete("/api/deletebook")]
        public async Task<IActionResult> Delete([FromBody] BookDTO model)
        {
            try
            {
                await _bookService.DeleteBook(model);
                return Ok(ApiResponse<string>.Succeeded("Data Deleted and Saved"));
            }
            catch (Exception ex)
            {

                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

    }
}
