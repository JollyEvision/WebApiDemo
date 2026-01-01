using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
namespace WebAPIDemo.Controllers.version2
{
    [ApiVersion("2.0")]
    [ApiExplorerSettings(GroupName = "v2")]
    public class HelloController : BaseApiController
    {
        [MapToApiVersion("2.0")]
        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Hello From Api Version 2 with more features");
        }
    }
}
