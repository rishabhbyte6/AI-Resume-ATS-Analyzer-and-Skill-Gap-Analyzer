using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class ATSScanner
    {
        [Key]
        public int ScanId { get; set; }

        public int ResumeId { get; set; }

        public int JobReqId { get; set; }

        public decimal AtsScore { get; set; }

        public string AtsFormat { get; set; }

        public string KeywordsMatch { get; set; }

        public DateTime ScannedAt { get; set; }

        [ForeignKey("ResumeId")]
        public Resume Resume { get; set; }

        [ForeignKey("JobReqId")]
        public JobRequirement JobRequirement { get; set; }
    }
}