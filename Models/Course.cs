using System.ComponentModel.DataAnnotations;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        public string CourseName { get; set; }

        public string Skill { get; set; }

        public string Provider { get; set; }

        public string CourseUrl { get; set; }

        // ADD THIS MISSING PROPERTY
        public ICollection<CourseRecommendation> CourseRecommendations { get; set; }
    }
}