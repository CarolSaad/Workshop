using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{
    public class AuthenticationController : BaseController
    {
        private readonly IUserManagementService _userService;

        public AuthenticationController(IUserManagementService userService)
        {
            _userService = userService;
        }

        [HttpPost("/api/authenticate")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            var token = await _userService.Authenticate(model);

            if (token == null)
                return Unauthorized(ApiResponse<string>.Fail("Invalid credentials"));
            return Ok(ApiResponse<string>.Succeeded(token));
        }
    }
}
