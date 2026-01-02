using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using WebAPIDemo.Entities;
using WebAPIDemo.Services;

namespace WebAPIDemo.Controllers.version1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class AuthController : BaseApiController
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) {
            _authService = authService;
        }

        [HttpPost("Login")]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult> Login(LoginUser loginUser)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest("Something Went Wrong!");
            }
            if(await _authService.Login(loginUser))
            {
                var tokenString = _authService.GenerateTokenString(loginUser);
                return Ok(tokenString);
            }
            return BadRequest();
        }

        [HttpPost("Register")]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult> Register(LoginUser loginUser)
        {
            if(await _authService.RegisterUser(loginUser))
            {
                return Ok("Successfully done");
            }
            return BadRequest();
        }
    }
}
