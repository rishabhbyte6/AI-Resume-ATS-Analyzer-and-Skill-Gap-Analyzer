using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class MissingSkill
    {
        [Key]
        public int MissingId { get; set; }

        public int AnalysisId { get; set; }

        public string SkillName { get; set; }

        public int? SkillId { get; set; }

        // Navigation property
        [ForeignKey("AnalysisId")]
        public SkillGapAnalysis SkillGapAnalysis { get; set; }

        // ADD THIS MISSING PROPERTY
        public ICollection<CourseRecommendation> CourseRecommendations { get; set; }
    }
}