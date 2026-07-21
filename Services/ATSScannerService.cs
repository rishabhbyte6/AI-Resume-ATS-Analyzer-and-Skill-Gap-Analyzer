using System.Text.RegularExpressions;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class ATSScannerService
    {
        private readonly GeminiService _geminiService;

        public ATSScannerService(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

        public async Task<ATSScanResult> ScanResumeAsync(string resumeText, string requiredSkills)
        {
            var result = new ATSScanResult();

            if (string.IsNullOrEmpty(resumeText) || string.IsNullOrEmpty(requiredSkills))
            {
                result.TotalScore = 0;
                result.SkillScore = 0;
                result.ExperienceScore = 0;
                result.SemanticScore = 0;
                result.ErrorMessage = "Resume text or job requirements missing";
                return result;
            }

            var normalizedResume = NormalizeText(resumeText);
            var requiredSkillsList = requiredSkills.Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            result.RequiredSkills = requiredSkillsList;

            var matchedSkills = new List<string>();
            var missingSkills = new List<string>();

            foreach (var skill in requiredSkillsList)
            {
                var normalizedSkill = NormalizeText(skill);
                if (normalizedResume.Contains(normalizedSkill))
                {
                    matchedSkills.Add(skill);
                }
                else
                {
                    missingSkills.Add(skill);
                }
            }

            result.MatchedSkills = matchedSkills;
            result.MissingSkills = missingSkills;

            // Calculate skill score (60% weight)
            double skillScore = requiredSkillsList.Count > 0
                ? (matchedSkills.Count * 60.0) / requiredSkillsList.Count
                : 0;
            result.SkillScore = Math.Round(skillScore, 2);

            // Calculate experience score (20% weight)
            int experienceYears = ExtractYearsOfExperience(normalizedResume);
            double expScore = Math.Min(20, experienceYears * 4);
            result.ExperienceYears = experienceYears;
            result.ExperienceScore = Math.Round(expScore, 2);

            // Calculate semantic score (20% weight)
            double semanticScore = 10; // Default if Gemini fails
            try
            {
                semanticScore = await GetGeminiScore(resumeText, requiredSkills);
            }
            catch { }
            result.SemanticScore = Math.Round(semanticScore, 2);

            // Calculate total score
            result.TotalScore = Math.Round(skillScore + expScore + semanticScore, 2);
            result.Feedback = GenerateFeedback(result.TotalScore, matchedSkills.Count, requiredSkillsList.Count);

            return result;
        }

        private string NormalizeText(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = text.ToLower();
            text = Regex.Replace(text, @"[^\w\s]", "");
            text = Regex.Replace(text, @"\s+", " ");
            return text.Trim();
        }

        private int ExtractYearsOfExperience(string text)
        {
            var match = Regex.Match(text, @"(\d+)[\+]?\s*(?:years?|yrs?)");
            return match.Success ? int.Parse(match.Groups[1].Value) : 0;
        }

        private async Task<double> GetGeminiScore(string resumeText, string requiredSkills)
        {
            try
            {
                var truncatedResume = resumeText.Length > 1500 ? resumeText.Substring(0, 1500) : resumeText;
                var prompt = $"Rate resume match for skills: {requiredSkills}. Resume: {truncatedResume}. Return only number 0-20:";
                var response = await _geminiService.GenerateContentAsync(prompt);
                if (double.TryParse(response, out double score))
                    return Math.Min(20, Math.Max(0, score));
                return 10;
            }
            catch
            {
                return 10;
            }
        }

        private string GenerateFeedback(double score, int matched, int total)
        {
            if (score >= 80) return $"Excellent! {matched}/{total} skills matched!";
            if (score >= 60) return $"Good! {matched}/{total} skills matched. Add missing skills.";
            if (score >= 40) return $"Fair. {matched}/{total} skills matched. Consider upskilling.";
            return $"Needs improvement. Only {matched}/{total} skills matched.";
        }
    }

    public class ATSScanResult
    {
        public double TotalScore { get; set; }
        public double SkillScore { get; set; }        // ← ADDED
        public double ExperienceScore { get; set; }   // ← ADDED
        public double SemanticScore { get; set; }     // ← ADDED
        public List<string> MatchedSkills { get; set; } = new List<string>();
        public List<string> MissingSkills { get; set; } = new List<string>();
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public int ExperienceYears { get; set; }
        public string Feedback { get; set; }
        public string ErrorMessage { get; set; }
    }
}