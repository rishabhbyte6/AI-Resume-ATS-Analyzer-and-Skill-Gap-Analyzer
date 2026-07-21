using System.Collections.Generic;
using System.Threading.Tasks;
using AI_based_Resume_Skill_Gap_Analyzer.Models;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces
{
    public interface IJobService
    {
        Task<List<JobRequirement>> GetAllJobsAsync();
        Task<List<JobRequirement>> GetJobsForUserAsync(int userId);
        Task<List<JobRequirement>> GetUserPrivateJobsAsync(int userId);
        Task<List<JobRequirement>> GetPublicJobsAsync();
        Task<JobRequirement> GetJobByIdAsync(int id);
        Task<bool> CreateJobAsync(JobDescription jobDescription, JobRequirement jobRequirement, int userId);
        Task<bool> DeleteJobAsync(int id, int userId);
        Task<List<JobDescription>> GetAllJobDescriptionsAsync();
    }
}