using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Models.ViewModels;  // ← ADD THIS LINE

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class SkillGapService
    {
        private readonly AppDbContext _context;
        private readonly ATSScannerService _atsService;
        private readonly CourseRecommendationService _courseService;

        public SkillGapService(AppDbContext context, ATSScannerService atsService, CourseRecommendationService courseService)
        {
            _context = context;
            _atsService = atsService;
            _courseService = courseService;
        }

        public async Task<SkillGapResultViewModel> AnalyzeSkillGapAsync(int resumeId, int jobId)
        {
            var resume = await _context.Resumes.FindAsync(resumeId);
            var job = await _context.JobRequirements.FindAsync(jobId);

            if (resume == null || job == null)
            {
                return new SkillGapResultViewModel
                {
                    Feedback = "Resume or Job not found"
                };
            }

            var atsResult = await _atsService.ScanResumeAsync(resume.ExtractedText, job.RequiredSkill);
            var recommendations = await _courseService.GetRecommendations(atsResult.MissingSkills);

            var result = new SkillGapResultViewModel
            {
                ResumeId = resumeId,
                ResumeName = resume.OriginalFileName,
                JobTitle = job.JobRole,
                ATSScore = atsResult.TotalScore,
                MatchedSkills = atsResult.MatchedSkills,
                MissingSkills = atsResult.MissingSkills,
                ExperienceYears = atsResult.ExperienceYears,
                Feedback = atsResult.Feedback,
                AnalysisDate = DateTime.Now,
                AISummary = $"Your resume matches {atsResult.MatchedSkills.Count} out of {atsResult.RequiredSkills.Count} required skills.",
                Strengths = atsResult.MatchedSkills.Take(3).ToList(),
                Weaknesses = atsResult.MissingSkills.Take(3).ToList(),
                RecommendedFocus = atsResult.MissingSkills.Take(2).ToList(),
                EstimatedTime = "4-6 weeks",
                CareerImpact = "Adding these skills will significantly improve your job prospects",
                Recommendations = recommendations.Select(r => new CourseRecommendationItem
                {
                    SkillName = r.SkillName,
                    Priority = r.Priority,
                    Courses = r.Courses.Select(c => new CourseItem
                    {
                        Name = c.Name,
                        Platform = c.Platform,
                        Duration = c.Duration,
                        Price = c.Price,
                        Url = c.Url,
                        Level = c.Level
                    }).ToList(),
                    LearningPath = r.LearningPath,
                    EstimatedHours = r.EstimatedHours
                }).ToList()
            };

            return result;
        }
    }
}