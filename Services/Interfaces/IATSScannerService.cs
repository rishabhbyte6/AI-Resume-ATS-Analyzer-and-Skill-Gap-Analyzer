using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.ViewModels;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces
{
    public interface IATSScannerService
    {
        Task<int> RunScanAsync(int resumeId, string jobDescription, int userId);

        Task<ScanResultViewModel?> GetResultAsync(int scanId, int userId);

        Task<List<ATSScanner>> GetHistoryAsync(int userId);

        (decimal Score, List<string> Matched, List<string> Missing, string Format)
            CalculateScore(string resumeText, string jobDescription);
    }
}