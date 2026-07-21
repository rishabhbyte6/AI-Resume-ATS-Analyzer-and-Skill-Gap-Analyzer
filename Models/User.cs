using System.ComponentModel.DataAnnotations;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }  // ← Must match database column "UserId"

        public string Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string? PasswordResetToken { get; set; }

        public DateTime? TokenExpiry { get; set; }

        public string Role { get; set; }

        public string Provider { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<Resume> Resumes { get; set; }
    }
}