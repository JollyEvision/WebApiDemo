using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPIDemo.Data;
using WebAPIDemo.Entities;
using Asp.Versioning;
using LazyCache;
using WebAPIDemo.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace WebAPIDemo.Controllers.version1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class UsersController(AppDbContext context, CacheService cacheService) : BaseApiController
    {
        [HttpGet]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<IReadOnlyList<User>>> GetAllUsers()
        {
            if (!cacheService.TryGetValue(CacheKeys.Users, out IReadOnlyList<User> users))
            {
                users = await context.Users
                                     .AsNoTracking()
                                     .ToListAsync();

                cacheService.Set(CacheKeys.Users, users, TimeSpan.FromSeconds(30));
            }

            return Ok(users);

            //var users = await context.Users.ToListAsync();
            //return users;
        }

        [HttpPost("create")]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<User>> Create([FromForm] User user)
        {
            if (user == null) { return BadRequest(); }
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return Ok(user);
        }

        //public async Task<ActionResult<User>> Login([FromForm]LoginDTO loginDTO)
        //{
           
        //}

    }
}
