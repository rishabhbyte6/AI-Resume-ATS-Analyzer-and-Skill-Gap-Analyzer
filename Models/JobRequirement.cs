using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class JobRequirement
    {
        [Key]
        public int RequirementId { get; set; }

        public int JobId { get; set; }

        public string JobRole { get; set; }

        public string ExperienceLevel { get; set; }

        public string RequiredSkill { get; set; }

        public string ParsedData { get; set; }

        public string Company { get; set; }

        public int? UserId { get; set; }

        // Navigation properties
        [ForeignKey("JobId")]
        public JobDescription JobDescription { get; set; }

        // ADD THESE MISSING PROPERTIES
        public ICollection<ATSScanner> ATSScanners { get; set; }

        public ICollection<SkillGapAnalysis> SkillGapAnalyses { get; set; }
    }
}