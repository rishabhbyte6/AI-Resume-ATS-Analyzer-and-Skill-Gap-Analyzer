using System.ComponentModel.DataAnnotations;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class JobDescription
    {
        [Key]
        public int JobId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string CompanyName { get; set; }

        public int OpeningCount { get; set; } = 1;

        public int? UserId { get; set; }

        // Navigation property
        public ICollection<JobRequirement> JobRequirements { get; set; }
    }
}