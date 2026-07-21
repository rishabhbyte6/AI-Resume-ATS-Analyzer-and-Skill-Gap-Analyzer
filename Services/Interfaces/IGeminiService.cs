namespace AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces
{
    public interface IGeminiService
    {
        Task<string> GetResponseAsync(string prompt);
    }
}