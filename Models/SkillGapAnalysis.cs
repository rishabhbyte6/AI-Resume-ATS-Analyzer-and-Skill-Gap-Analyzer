using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class SkillGapAnalysis
    {
        [Key]
        public int AnalysisId { get; set; }

        public int ResumeId { get; set; }

        public int RequirementId { get; set; }

        public string DetectedSkills { get; set; }

        public string MissingSkills { get; set; }

        public string AnalysisData { get; set; }

        public decimal SkillGapScore { get; set; }

        public DateTime AnalyzedAt { get; set; }

        // Navigation properties
        [ForeignKey("ResumeId")]
        public Resume Resume { get; set; }

        [ForeignKey("RequirementId")]
        public JobRequirement JobRequirement { get; set; }

        // ADD THIS MISSING PROPERTY
        public ICollection<MissingSkill> MissingSkillsList { get; set; }
    }
}