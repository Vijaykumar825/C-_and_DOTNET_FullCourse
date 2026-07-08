using ContactManagement.DAL.Models;

namespace ContactManagement.DAL.Repository
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByUsernameAsync(string username);
        Task RegisterUserAsync(User user);
    }
}
