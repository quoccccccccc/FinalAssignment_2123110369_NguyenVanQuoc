using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Interfaces.Services;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var hash = HashPassword(password);

            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u =>
                    u.Username == username &&
                    u.PasswordHash == hash &&
                    u.IsActive);
        }

        // ============================
        // ✅ ĐỔI MẬT KHẨU
        // ============================
        public async Task<bool> ChangePasswordAsync(
            int userId,
            string oldPassword,
            string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            var oldHash = HashPassword(oldPassword);
            if (user.PasswordHash != oldHash)
                return false;

            user.PasswordHash = HashPassword(newPassword);
            await _context.SaveChangesAsync();

            return true;
        }

        // ============================
        // HASH
        // ============================
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }
}
