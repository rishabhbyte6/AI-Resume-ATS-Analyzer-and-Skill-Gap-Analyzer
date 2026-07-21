using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class CourseRecommendation
    {
        [Key]
        public int Id { get; set; }

        public int MissingId { get; set; }

        public int CourseId { get; set; }

        // Navigation properties
        [ForeignKey("MissingId")]
        public MissingSkill MissingSkill { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; }
    }
}