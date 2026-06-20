using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Services;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{
    //[Authorize(Roles = "Admin")]

    public class UserController : BaseController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        //Get All

        [HttpGet("/api/getallusers")]
        public IActionResult Get()
        {
            try
            {
                var data = _userService.GetAllUsers();
                return Ok(ApiResponse<IEnumerable<ApplicationUser>>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Get By Id

        [HttpGet("/api/getuserbyid/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            try
            {
                var data = await _userService.GetUserBy(id);
                return Ok(ApiResponse<ApplicationUser>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Create 

        //[HttpPost("/api/createuser")]
        //public async Task<IActionResult> Create([FromBody]ApplicationUser model)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            await _userService.CreateRole(model);
        //            return Ok(ApiResponse<string>.Succeeded("Data Created and Saved"));
        //        }
        //        return Ok(ApiResponse<string>.Succeeded("Validation Exception"));
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogger.Logs(ex.Message);
        //        return NotFound(ApiResponse<string>.Fail(ex.Message));
        //    }
        //}

        //Update

        [HttpPut("/api/edituser")]
        public async Task<IActionResult> Put([FromBody] ApplicationUser model)
        {
            try
            {
                await _userService.UpdateUser(model);
                return Ok(ApiResponse<string>.Succeeded("Data Updated and Saved"));
            }
            catch (Exception ex)
            {

                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Delete

        [HttpDelete("/api/deleteuser")]
        public async Task<IActionResult> Delete([FromBody] ApplicationUser model)
        {
            try
            {
                await _userService.DeleteUser(model);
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
