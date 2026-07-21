using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class AccountService : IAccountService
    {
        private readonly AppDbContext _context;

        public AccountService(AppDbContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return $"{Convert.ToBase64String(salt)}:{hashed}";
        }

        private bool VerifyPassword(string hashedPasswordWithSalt, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(hashedPasswordWithSalt))
                    return false;

                if (!hashedPasswordWithSalt.Contains(':'))
                {
                    return hashedPasswordWithSalt == password;
                }

                var parts = hashedPasswordWithSalt.Split(':');
                if (parts.Length != 2)
                    return false;

                var salt = Convert.FromBase64String(parts[0]);
                var storedHash = parts[1];

                string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 256 / 8));

                return storedHash == hashed;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RegisterAsync(string name, string email, string password)
        {
            if (await EmailExistsAsync(email))
                return false;

            var user = new User
            {
                Name = name,
                Email = email,
                Password = HashPassword(password),
                Role = "User",
                Provider = "local",
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, int UserId, string Role)> LoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return (false, 0, null);

            if (VerifyPassword(user.Password, password))
            {
                if (!user.Password.Contains(':'))
                {
                    user.Password = HashPassword(password);
                    await _context.SaveChangesAsync();
                }
                return (true, user.UserId, user.Role);
            }

            return (false, 0, null);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<string> GetUserRoleAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user?.Role ?? "User";
        }

        // PROFILE METHODS
        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<bool> UpdateProfileAsync(int userId, string name, string email)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                // Check if email already exists for another user
                var emailExists = await _context.Users.AnyAsync(u => u.Email == email && u.UserId != userId);
                if (emailExists) return false;

                user.Name = name;
                user.Email = email;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                // Verify current password
                if (!VerifyPassword(user.Password, currentPassword))
                    return false;

                // Update to new password
                user.Password = HashPassword(newPassword);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // FORGOT PASSWORD METHODS
        public async Task<bool> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            // Generate a secure random token
            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

            // Store token in user record
            user.PasswordResetToken = token;
            user.TokenExpiry = DateTime.Now.AddHours(1);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            // Check if token is valid and not expired
            if (user.PasswordResetToken != token || user.TokenExpiry < DateTime.Now)
                return false;

            // Update password
            user.Password = HashPassword(newPassword);
            user.PasswordResetToken = null;
            user.TokenExpiry = null;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}