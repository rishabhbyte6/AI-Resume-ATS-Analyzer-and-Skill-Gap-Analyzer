using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Services;
using AI_based_Resume_Skill_Gap_Analyzer.Models.ViewModels;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
    [Authorize]
    public class SkillGapController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ATSScannerService _atsService;
        private readonly CourseRecommendationService _courseService;
        private readonly GeminiService _geminiService;

        public SkillGapController(AppDbContext context, ATSScannerService atsService,
                                  CourseRecommendationService courseService, GeminiService geminiService)
        {
            _context = context;
            _atsService = atsService;
            _courseService = courseService;
            _geminiService = geminiService;
        }

        // GET: SkillGap/Analyze
        public async Task<IActionResult> Analyze(int resumeId, int jobId)
        {
            var resume = await _context.Resumes.FindAsync(resumeId);
            var job = await _context.JobRequirements.FindAsync(jobId);

            if (resume == null || job == null)
            {
                TempData["Error"] = "Resume or Job not found";
                return RedirectToAction("Scan", "ATSScanner");
            }

            var atsResult = await _atsService.ScanResumeAsync(resume.ExtractedText, job.RequiredSkill);
            var recommendations = await _courseService.GetRecommendations(atsResult.MissingSkills);

            // Save to database for history
            var skillGapAnalysis = new SkillGapAnalysis
            {
                ResumeId = resumeId,
                RequirementId = jobId,
                DetectedSkills = string.Join(", ", atsResult.MatchedSkills),
                MissingSkills = string.Join(", ", atsResult.MissingSkills),
                SkillGapScore = (decimal)(100 - atsResult.TotalScore),
                AnalyzedAt = DateTime.Now,
                AnalysisData = ""
            };
            _context.SkillGapAnalyses.Add(skillGapAnalysis);
            await _context.SaveChangesAsync();

            var viewModel = new SkillGapViewModel
            {
                ResumeName = resume.OriginalFileName,
                JobTitle = job.JobRole,
                ATSScore = atsResult.TotalScore,
                MatchedSkills = atsResult.MatchedSkills,
                MissingSkills = atsResult.MissingSkills,
                ExperienceYears = atsResult.ExperienceYears,
                Feedback = atsResult.Feedback,
                Recommendations = recommendations,
                AIAnalysis = new AIAnalysisViewModel
                {
                    Summary = "Focus on acquiring the missing skills listed below.",
                    Strengths = atsResult.MatchedSkills.Take(3).ToList(),
                    Weaknesses = atsResult.MissingSkills.Take(3).ToList(),
                    RecommendedFocus = atsResult.MissingSkills.Take(2).ToList(),
                    EstimatedTime = "4-6 weeks",
                    CareerImpact = "Adding these skills will improve your job prospects"
                }
            };

            return View(viewModel);
        }

        // GET: SkillGap/History
        public async Task<IActionResult> History()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var analysisHistory = await _context.SkillGapAnalyses
                .Include(s => s.Resume)
                .Include(s => s.JobRequirement)
                .Where(s => s.Resume.UserId == userId)
                .OrderByDescending(s => s.AnalyzedAt)
                .ToListAsync();

            return View("History", analysisHistory);
        }
    }
}