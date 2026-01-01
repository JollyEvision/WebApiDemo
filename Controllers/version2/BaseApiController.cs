using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace WebAPIDemo.Controllers.version2
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[Controller]")]
    public class BaseApiController : ControllerBase
    {
            
    }
}
