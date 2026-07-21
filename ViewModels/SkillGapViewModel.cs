using AI_based_Resume_Skill_Gap_Analyzer.Services;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models.ViewModels
{
    public class SkillGapViewModel
    {
        public string ResumeName { get; set; }
        public string JobTitle { get; set; }
        public double ATSScore { get; set; }
        public List<string> MatchedSkills { get; set; } = new List<string>();
        public List<string> MissingSkills { get; set; } = new List<string>();
        public int ExperienceYears { get; set; }
        public string Feedback { get; set; }
        public List<SkillRecommendation> Recommendations { get; set; } = new List<SkillRecommendation>();
        public AIAnalysisViewModel AIAnalysis { get; set; }
    }

    public class AIAnalysisViewModel
    {
        public string Summary { get; set; }
        public List<string> Strengths { get; set; } = new List<string>();
        public List<string> Weaknesses { get; set; } = new List<string>();
        public List<string> RecommendedFocus { get; set; } = new List<string>();
        public string EstimatedTime { get; set; }
        public string CareerImpact { get; set; }
    }
}