using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.Features.Users.Models;
using ProductAPI.Features.Users.DTOs;
using System.Security.Cryptography;
using System.Text;

namespace ProductAPI.Features.Users.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        // Registro
        public async Task<UserDTO?> RegisterAsync(RegisterDTO dto)
        {
            // Verificar si ya existe
            if (await _context.Users.AnyAsync(u => u.UserName == dto.UserName))
                return null;

            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password),
                CreatedDate = DateTimeOffset.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email
            };
        }

        // Login
        public async Task<User?> LoginAsync(LoginDTO dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
            if (user == null) return null;

            var hashed = HashPassword(dto.Password);
            return user.PasswordHash == hashed ? user : null;
        }

        // Hash simple
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
