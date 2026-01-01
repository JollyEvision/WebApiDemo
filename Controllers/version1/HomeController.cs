using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace WebAPIDemo.Controllers.version1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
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
