using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class Resume
    {
        [Key]
        public int ResumeId { get; set; }

        public int UserId { get; set; }

        public string OriginalFileName { get; set; }

        public string FilePath { get; set; }

        public DateTime UploadDate { get; set; }

        public string ExtractedText { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public User User { get; set; }

        // ADD THESE MISSING PROPERTIES
        public ICollection<ATSScanner> ATSScanners { get; set; }

        public ICollection<SkillGapAnalysis> SkillGapAnalyses { get; set; }
    }
}