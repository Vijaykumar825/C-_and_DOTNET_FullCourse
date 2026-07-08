using AuthService.Models;

namespace AuthService.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User> RegisterAsync(User user);
        Task<bool> UserExistsAsync(string username);
    }
}
