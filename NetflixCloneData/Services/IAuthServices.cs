using NetflixCloneData.Models;

namespace NetflixCloneData.Services
{
    public interface IAuthServices
    {
        Task<string> LoginAsync(UserDto request);
        Task<Models.User?> RegisterAsync(UserDto request);
    }
}