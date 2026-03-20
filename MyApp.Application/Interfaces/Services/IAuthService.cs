using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<User?> LoginAsync(string username, string password);
        Task<bool> ChangePasswordAsync(
          int userId,
          string oldPassword,
          string newPassword
            );
    }
}
