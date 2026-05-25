using Microsoft.AspNetCore.Mvc;

namespace User.API.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new[] { "User A", "User B", "User C" });
        }
    }
}
