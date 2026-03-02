using SafeVault.Models;
using System.Threading.Tasks;

namespace SafeVault.Services
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(RegisterViewModel model);
        Task<User> AuthenticateAsync(string username, string password);
        Task<User> GetUserByUsernameAsync(string username);
    }
}