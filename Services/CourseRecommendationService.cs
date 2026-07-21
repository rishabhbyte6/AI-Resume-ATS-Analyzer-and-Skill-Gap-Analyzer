using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class CourseRecommendationService
    {
        private readonly GeminiService _geminiService;

        public CourseRecommendationService(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

        public async Task<List<SkillRecommendation>> GetRecommendations(List<string> missingSkills)
        {
            var recommendations = new List<SkillRecommendation>();

            foreach (var skill in missingSkills)
            {
                var recommendation = new SkillRecommendation
                {
                    SkillName = skill,
                    Priority = DeterminePriority(skill),
                    Courses = await GetGeminiCoursesForSkill(skill),
                    LearningPath = GenerateLearningPath(skill),
                    EstimatedHours = GetEstimatedHours(skill)
                };
                recommendations.Add(recommendation);
            }

            return recommendations.OrderBy(r => r.Priority == "High" ? 1 : r.Priority == "Medium" ? 2 : 3).ToList();
        }

        private string DeterminePriority(string skill)
        {
            var high = new[] { "Python", "Java", "JavaScript", "SQL", "AWS", "React", "C#", ".NET" };
            var medium = new[] { "Docker", "Git", "MongoDB", "TypeScript", "Angular", "Node.js" };

            if (high.Contains(skill, StringComparer.OrdinalIgnoreCase)) return "High";
            if (medium.Contains(skill, StringComparer.OrdinalIgnoreCase)) return "Medium";
            return "Low";
        }

        private async Task<List<CourseInfo>> GetGeminiCoursesForSkill(string skill)
        {
            var prompt = $@"Recommend 3 online courses for learning {skill}. Include different platforms like Udemy, Coursera, edX, YouTube. Mix free and paid courses. Return as JSON array with fields: Name, Platform, Duration, Price, Url, Level.";

            try
            {
                var response = await _geminiService.GenerateContentAsync(prompt);
                var cleanedResponse = CleanJsonResponse(response);

                if (!string.IsNullOrEmpty(cleanedResponse))
                {
                    var courses = JsonSerializer.Deserialize<List<CourseInfo>>(cleanedResponse);
                    if (courses != null && courses.Any())
                    {
                        return courses;
                    }
                }

                return GetFallbackCourses(skill);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gemini API error for {skill}: {ex.Message}");
                return GetFallbackCourses(skill);
            }
        }

        private string CleanJsonResponse(string response)
        {
            if (string.IsNullOrEmpty(response)) return "[]";

            response = response.Replace("```json", "");
            response = response.Replace("```", "");
            response = response.Trim();

            if (!response.StartsWith("["))
            {
                response = "[" + response + "]";
            }

            return response;
        }

        private List<CourseInfo> GetFallbackCourses(string skill)
        {
            var encodedSkill = Uri.EscapeDataString(skill);

            return new List<CourseInfo>
            {
                new CourseInfo
                {
                    Name = $"{skill} Complete Course",
                    Platform = "Coursera",
                    Duration = "30-40 hours",
                    Price = "Free",
                    Url = $"https://www.coursera.org/search?query={encodedSkill}",
                    Level = "Beginner"
                },
                new CourseInfo
                {
                    Name = $"{skill} Masterclass",
                    Platform = "Udemy",
                    Duration = "40-50 hours",
                    Price = "$15-20",
                    Url = $"https://www.udemy.com/courses/search/?q={encodedSkill}",
                    Level = "All Levels"
                },
                new CourseInfo
                {
                    Name = $"{skill} Tutorial",
                    Platform = "YouTube",
                    Duration = "10-20 hours",
                    Price = "Free",
                    Url = $"https://www.youtube.com/results?search_query={encodedSkill}+tutorial",
                    Level = "Beginner"
                }
            };
        }

        private List<string> GenerateLearningPath(string skill)
        {
            var priority = DeterminePriority(skill);
            if (priority == "High")
            {
                return new List<string>
                {
                    "Complete a comprehensive course (2-4 weeks)",
                    "Build 2-3 real-world projects",
                    "Get certified in the skill",
                    "Add to your portfolio and resume"
                };
            }
            if (priority == "Medium")
            {
                return new List<string>
                {
                    "Learn fundamentals through online courses",
                    "Build one portfolio project",
                    "Add skill to your resume"
                };
            }
            return new List<string>
            {
                "Complete introductory tutorial",
                "Practice basic concepts",
                "Add to skills section"
            };
        }

        private int GetEstimatedHours(string skill)
        {
            var priority = DeterminePriority(skill);
            return priority == "High" ? 60 : priority == "Medium" ? 35 : 20;
        }
    }

    public class SkillRecommendation
    {
        public string SkillName { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public List<CourseInfo> Courses { get; set; } = new List<CourseInfo>();
        public List<string> LearningPath { get; set; } = new List<string>();
        public int EstimatedHours { get; set; }
    }

    public class CourseInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
    }
}