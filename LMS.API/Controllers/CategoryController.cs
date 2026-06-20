using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{
    //[Authorize(Roles = "Admin, User, Manager")]

    public class CategoryController : BaseController
    {
        private readonly IBookCategoryService _bookCategoryService;

        public CategoryController(IBookCategoryService bookCategoryService)
        {
            _bookCategoryService = bookCategoryService;
        }

        //Get All

        [HttpGet("/api/getallbookcategories/{pageNumber}/{pageSize}")]
        public async Task<IActionResult> Get(int pageNumber, int pageSize)
        {
            try
            {
                var data = await _bookCategoryService.GetAllCategories(pageNumber, pageSize);
                return Ok(ApiResponse<IEnumerable<CategoryDTO>>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Get By Id

        [HttpGet("/api/getbookcategoriesbyid/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var data = await _bookCategoryService.GetCategoryBy(id);
                return Ok(ApiResponse<CategoryDTO>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Create

        [HttpPost("/api/createbookcategory")]
        public async Task<IActionResult> Create([FromBody]CategoryDTO model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _bookCategoryService.CreateCategory(model);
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

        [HttpPut("/api/editbookcategory")]
        public async Task<IActionResult> Put([FromBody] CategoryDTO model)
        {
            try
            {
                await _bookCategoryService.UpdateCategory(model);
                return Ok(ApiResponse<string>.Succeeded("Data Updated and Saved"));
            }
            catch (Exception ex)
            {

                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Delete

        [HttpDelete("/api/deletebookcategory")]
        public async Task<IActionResult> Delete([FromBody] CategoryDTO model)
        {
            try
            {
                await _bookCategoryService.DeleteCategory(model);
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
