using System.Threading.Tasks;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<int> GetTotalResumeCountAsync(int userId);
        Task<int> GetTotalScansCountAsync(int userId);
        Task<int> GetTotalJobsCountAsync(int userId);
        Task<double> GetAverageScoreAsync(int userId);
        Task<DashboardStats> GetDashboardStatsAsync(int userId);
    }

    public class DashboardStats
    {
        public int TotalResumes { get; set; }
        public int TotalScans { get; set; }
        public int TotalJobs { get; set; }
        public double AverageScore { get; set; }
        public int ThisMonthScans { get; set; }
        public List<RecentScan> RecentScans { get; set; } = new List<RecentScan>();
    }

    public class RecentScan
    {
        public string JobTitle { get; set; }
        public double Score { get; set; }
        public DateTime ScannedAt { get; set; }
    }
}