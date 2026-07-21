using System.Collections.Generic;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models
{
    public class AnalysisResult
    {
        public int ATSScore { get; set; } = 0;

        public List<string> Skills { get; set; } = new List<string>();

        public List<string> MissingSkills { get; set; } = new List<string>();

        public List<string> CourseRecommendations { get; set; } = new List<string>();

        public string Feedback { get; set; } = string.Empty;

        // Optional: useful later for ATS advanced scoring
        public int KeywordMatchScore { get; set; } = 0;

        public int FormattingScore { get; set; } = 0;
    }
}