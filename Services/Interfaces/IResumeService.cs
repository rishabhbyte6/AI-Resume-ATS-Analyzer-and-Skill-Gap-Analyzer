using AI_based_Resume_Skill_Gap_Analyzer.Models;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces
{
    public interface IResumeService
    {
        Task<(bool Success, string Error)> UploadAsync(IFormFile file, int userId);
        Task<List<Resume>> GetByUserAsync(int userId);
        Task<bool> DeleteAsync(int resumeId, int userId);
        Task<Resume> GetByIdAsync(int id);
        string ExtractText(string filePath);
    }
}
