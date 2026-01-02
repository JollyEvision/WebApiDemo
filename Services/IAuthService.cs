using WebAPIDemo.Entities;

namespace WebAPIDemo.Services
{
    public interface IAuthService
    {
        string GenerateTokenString(LoginUser loginUser);
        Task<bool> Login(LoginUser loginUser);
        Task<bool> RegisterUser(LoginUser loginUser);
    }
}