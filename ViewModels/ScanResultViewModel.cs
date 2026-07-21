using System.Collections.Generic;

namespace AI_based_Resume_Skill_Gap_Analyzer.ViewModels
{
    public class ScanResultViewModel
    {
        public string CandidateName { get; set; } = string.Empty;

        public string ResumeFileName { get; set; } = string.Empty;

        public int ATSScore { get; set; }

        public string Feedback { get; set; } = string.Empty;

        public List<string> Skills { get; set; } = new List<string>();

        public List<string> MissingSkills { get; set; } = new List<string>();

        public List<CourseViewModel> CourseRecommendations { get; set; } = new List<CourseViewModel>();
    }

    public class CourseViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Link { get; set; } = string.Empty;
    }
}