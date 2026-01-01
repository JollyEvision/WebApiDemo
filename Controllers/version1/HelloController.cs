using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
namespace WebAPIDemo.Controllers.version1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class HelloController : BaseApiController
    {
        [HttpGet]
        [MapToApiVersion("1.0")]
        public IActionResult Index()
        {
            return Ok("Hello From api version 1");
        }
    }
}
