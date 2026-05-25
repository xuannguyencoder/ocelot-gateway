using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    [Route("api/blogs")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new[] { "Blog A", "Blog B", "Blog C" });
        }
    }
}
