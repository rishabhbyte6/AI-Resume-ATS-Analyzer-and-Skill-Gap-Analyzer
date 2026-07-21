using System.Threading.Tasks;
using AI_based_Resume_Skill_Gap_Analyzer.Models.ViewModels;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces
{
    public interface ISkillGapService
    {
        Task<SkillGapResultViewModel> AnalyzeSkillGapAsync(int resumeId, int jobId);
    }
}