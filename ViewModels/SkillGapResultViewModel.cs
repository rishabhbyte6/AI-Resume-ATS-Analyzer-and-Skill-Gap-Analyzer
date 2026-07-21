using System;
using System.Collections.Generic;

namespace AI_based_Resume_Skill_Gap_Analyzer.Models.ViewModels
{
    public class SkillGapResultViewModel
    {
        public int ResumeId { get; set; }
        public string ResumeName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public double ATSScore { get; set; }
        public List<string> MatchedSkills { get; set; } = new List<string>();
        public List<string> MissingSkills { get; set; } = new List<string>();
        public int ExperienceYears { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public DateTime AnalysisDate { get; set; } = DateTime.Now;

        // AI Analysis properties
        public string AISummary { get; set; } = string.Empty;
        public List<string> Strengths { get; set; } = new List<string>();
        public List<string> Weaknesses { get; set; } = new List<string>();
        public List<string> RecommendedFocus { get; set; } = new List<string>();
        public string EstimatedTime { get; set; } = string.Empty;
        public string CareerImpact { get; set; } = string.Empty;

        // Course recommendations
        public List<CourseRecommendationItem> Recommendations { get; set; } = new List<CourseRecommendationItem>();
    }

    public class CourseRecommendationItem
    {
        public string SkillName { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public List<CourseItem> Courses { get; set; } = new List<CourseItem>();
        public List<string> LearningPath { get; set; } = new List<string>();
        public int EstimatedHours { get; set; }
    }

    public class CourseItem
    {
        public string Name { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
    }
}