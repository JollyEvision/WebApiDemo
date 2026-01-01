using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPIDemo.Data;
using WebAPIDemo.Entities;
using Asp.Versioning;

namespace WebAPIDemo.Controllers.version1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class UsersController(AppDbContext context) : BaseApiController
    {

        [HttpGet]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<IReadOnlyList<User>>> GetAllUsers()
        {
            var users = await context.Users.ToListAsync();
            return users;
        }

        [HttpPost("create")]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<User>> Create([FromForm]User user)
        {
            if (user == null) { return BadRequest(); }
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return Ok(user);
        }
    }
}
