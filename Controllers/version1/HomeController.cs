using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;

namespace WebAPIDemo.Controllers.version1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Authorize]
    public class HomeController : BaseApiController
    {
        [HttpGet]
        [MapToApiVersion("1.0")]
        public ActionResult Index()
        {
            return Content("<h1>Index Of WebAPiDemo</h1>", "text/html");
        }

    }
}
