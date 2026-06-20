using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{
    //[Authorize(Roles = "Admin, Manager, User")]

    public class BorrowController : BaseController
    {
        private readonly IBorrowService _borrowService;

        public BorrowController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        //Get All

        [HttpGet("/api/getallborrows/{pageNumber}/{pageSize}")]
        public async Task<IActionResult> Get(int pageNumber, int pageSize)
        {
            try
            {
                var data = await _borrowService.GetAllBorrows(pageNumber, pageSize);
                return Ok(ApiResponse<IEnumerable<BorrowDTO>>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Get By Id

        [HttpGet("/api/getborrowbyid/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var data = await _borrowService.GetBorrowBy(id);
                return Ok(ApiResponse<BorrowDTO>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Create

        [HttpPost("/api/createborrow")]
        public async Task<IActionResult> Create([FromBody] BorrowDTO model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _borrowService.CreateBorrow(model);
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

    }
}

