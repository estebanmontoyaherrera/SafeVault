using Microsoft.EntityFrameworkCore;
using SafeVault.API.Data;
using SafeVault.API.Models;
using System.Security.Cryptography;
using System.Text;

namespace SafeVault.API.Services
{
    public class AuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> Register(string email, string password)
        {
            var hash = HashPassword(password);

            var user = new User
            {
                Email = email,
                PasswordHash = hash,
                Role = "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User> Login(string email, string password)
        {
            var hash = HashPassword(password);

            return await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.PasswordHash == hash);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
    }
}