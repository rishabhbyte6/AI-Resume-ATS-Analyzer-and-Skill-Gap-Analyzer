using AI_based_Resume_Skill_Gap_Analyzer.Models;

namespace AI_based_Resume_Skill_Gap_Analyzer.ViewModels
{
    public class DashboardViewModel
    {
        public string UserName { get; set; } = string.Empty;
        public int TotalResumes { get; set; }
        public int TotalScans { get; set; }
        public int TotalAnalyses { get; set; }
        public int TotalJobs { get; set; }
        public List<ATSScanner> RecentScans { get; set; } = new();
        public List<SkillGapAnalysis> RecentAnalyses { get; set; } = new();
    }
}
