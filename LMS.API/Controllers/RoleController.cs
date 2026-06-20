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

    public class RoleController : BaseController
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        //Get All

        [HttpGet("/api/getallroles")]
        public IActionResult Get()
        {
            try
            {
                var data = _roleService.GetAllRoles();
                return Ok(ApiResponse<IEnumerable<ApplicationRole>>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Get By Id

        [HttpGet("/api/getrolebyid/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            try
            {
                var data = await _roleService.GetRoleBy(id);
                return Ok(ApiResponse<ApplicationRole>.Succeeded(data));
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Create

        [HttpPost("/api/createrole")]
        public async Task<IActionResult> Create([FromBody]ApplicationRole model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _roleService.CreateRole(model);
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

        [HttpPut("/api/editrole")]
        public async Task<IActionResult> Put([FromBody] ApplicationRole model)
        {
            try
            {
                await _roleService.UpdateRole(model);
                return Ok(ApiResponse<string>.Succeeded("Data Updated and Saved"));
            }
            catch (Exception ex)
            {

                ExceptionLogger.Logs(ex.Message);
                return NotFound(ApiResponse<string>.Fail(ex.Message));
            }
        }

        //Delete

        [HttpDelete("/api/deleterole")]
        public async Task<IActionResult> Delete([FromBody] ApplicationRole model)
        {
            try
            {
                await _roleService.DeleteRole(model);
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
