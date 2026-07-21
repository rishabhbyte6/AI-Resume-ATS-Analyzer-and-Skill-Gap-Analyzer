using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class JobService : IJobService
    {
        private readonly AppDbContext _context;

        public JobService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<JobRequirement>> GetAllJobsAsync()
        {
            return await _context.JobRequirements
                .Include(j => j.JobDescription)
                .ToListAsync();
        }

        public async Task<List<JobRequirement>> GetJobsForUserAsync(int userId)
        {
            return await _context.JobRequirements
                .Include(j => j.JobDescription)
                .Where(j => j.UserId == null || j.UserId == userId)
                .OrderBy(j => j.UserId == null ? 0 : 1)
                .ThenBy(j => j.JobRole)
                .ToListAsync();
        }

        public async Task<JobRequirement> GetJobByIdAsync(int id)
        {
            return await _context.JobRequirements
                .Include(j => j.JobDescription)
                .FirstOrDefaultAsync(j => j.RequirementId == id);
        }

        public async Task<bool> CreateJobAsync(JobDescription jobDescription, JobRequirement jobRequirement, int userId)
        {
            try
            {
                // Set UserId
                jobDescription.UserId = userId;
                jobRequirement.UserId = userId;

                // Set default for OpeningCount
                if (jobDescription.OpeningCount <= 0)
                    jobDescription.OpeningCount = 1;

                // Save JobDescription
                _context.JobDescriptions.Add(jobDescription);
                await _context.SaveChangesAsync();

                // Link and save JobRequirement
                jobRequirement.JobId = jobDescription.JobId;
                _context.JobRequirements.Add(jobRequirement);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Job Creation Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteJobAsync(int id, int userId)
        {
            var job = await _context.JobRequirements
                .FirstOrDefaultAsync(j => j.RequirementId == id && j.UserId == userId);

            if (job == null) return false;

            _context.JobRequirements.Remove(job);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<JobDescription>> GetAllJobDescriptionsAsync()
        {
            return await _context.JobDescriptions.ToListAsync();
        }

        public async Task<List<JobRequirement>> GetUserPrivateJobsAsync(int userId)
        {
            return await _context.JobRequirements
                .Include(j => j.JobDescription)
                .Where(j => j.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<JobRequirement>> GetPublicJobsAsync()
        {
            return await _context.JobRequirements
                .Include(j => j.JobDescription)
                .Where(j => j.UserId == null)
                .ToListAsync();
        }
    }
}