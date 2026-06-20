using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{

    [EnableCors("AllowSpecificOrigins")]
    [Route("[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
    }
}
