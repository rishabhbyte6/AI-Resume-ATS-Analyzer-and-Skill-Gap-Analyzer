using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalResumeCountAsync(int userId)
        {
            return await _context.Resumes.CountAsync(r => r.UserId == userId);
        }

        public async Task<int> GetTotalScansCountAsync(int userId)
        {
            // Simplified query - avoid complex joins
            var scans = await _context.ATSScanners.ToListAsync();
            return scans.Count;
        }

        public async Task<int> GetTotalJobsCountAsync(int userId)
        {
            return await _context.JobRequirements.CountAsync();
        }

        public async Task<double> GetAverageScoreAsync(int userId)
        {
            var scans = await _context.ATSScanners.ToListAsync();
            if (!scans.Any()) return 0;
            return scans.Average(s => (double)s.AtsScore);
        }

        public async Task<DashboardStats> GetDashboardStatsAsync(int userId)
        {
            var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var scans = await _context.ATSScanners
                .Include(s => s.JobRequirement)
                .OrderByDescending(s => s.ScannedAt)
                .Take(5)
                .ToListAsync();

            var thisMonthScans = await _context.ATSScanners
                .CountAsync(s => s.ScannedAt >= currentMonth);

            // Get resume count directly
            var resumeCount = await _context.Resumes.CountAsync();

            return new DashboardStats
            {
                TotalResumes = resumeCount,
                TotalScans = scans.Count,
                TotalJobs = await GetTotalJobsCountAsync(userId),
                AverageScore = await GetAverageScoreAsync(userId),
                ThisMonthScans = thisMonthScans,
                RecentScans = scans.Select(s => new RecentScan
                {
                    JobTitle = s.JobRequirement?.JobRole ?? "Unknown",
                    Score = (double)s.AtsScore,
                    ScannedAt = s.ScannedAt
                }).ToList()
            };
        }
    }
}