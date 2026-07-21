using System.Threading.Tasks;
using AI_based_Resume_Skill_Gap_Analyzer.Models;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces
{
    public interface IAccountService
    {
        Task<bool> RegisterAsync(string name, string email, string password);
        Task<(bool Success, int UserId, string Role)> LoginAsync(string email, string password);
        Task<bool> GeneratePasswordResetTokenAsync(string email);
        Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
        Task<bool> EmailExistsAsync(string email);
        Task<string> GetUserRoleAsync(int userId);

        // NEW METHODS FOR PROFILE
        Task<User> GetUserByIdAsync(int userId);
        Task<bool> UpdateProfileAsync(int userId, string name, string email);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    }
}