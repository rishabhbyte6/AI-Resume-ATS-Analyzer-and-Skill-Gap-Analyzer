using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Services;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
    [Authorize]
    public class ATSScannerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ATSScannerService _atsService;

        public ATSScannerController(AppDbContext context, ATSScannerService atsService)
        {
            _context = context;
            _atsService = atsService;
        }

        // GET: ATSScanner/Scan
        public async Task<IActionResult> Scan()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var resumes = await _context.Resumes
                .Where(r => r.UserId == userId)
                .ToListAsync();

            var jobs = await _context.JobRequirements
                .Include(j => j.JobDescription)
                .Where(j => j.UserId == null || j.UserId == userId)
                .OrderBy(j => j.UserId == null ? 0 : 1)
                .ThenBy(j => j.JobRole)
                .ToListAsync();

            ViewBag.Resumes = resumes;
            ViewBag.Jobs = jobs;
            return View();
        }

        // POST: ATSScanner/Scan
        [HttpPost]
        public async Task<IActionResult> Scan(int resumeId, int jobId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var resume = await _context.Resumes
                .FirstOrDefaultAsync(r => r.ResumeId == resumeId && r.UserId == userId);

            var job = await _context.JobRequirements
                .FirstOrDefaultAsync(j => j.RequirementId == jobId && (j.UserId == null || j.UserId == userId));

            if (resume == null || job == null)
            {
                TempData["Error"] = "Resume or Job not found";
                return RedirectToAction("Scan");
            }

            if (string.IsNullOrEmpty(resume.ExtractedText))
            {
                TempData["Error"] = "Resume text could not be extracted. Please upload a valid PDF or DOCX file.";
                return RedirectToAction("Scan");
            }

            var result = await _atsService.ScanResumeAsync(resume.ExtractedText, job.RequiredSkill);

            // Save scan to database
            var scan = new ATSScanner
            {
                ResumeId = resumeId,
                JobReqId = jobId,
                AtsScore = (decimal)result.TotalScore,
                AtsFormat = "Standard",
                KeywordsMatch = string.Join(", ", result.MatchedSkills),
                ScannedAt = DateTime.Now
            };
            _context.ATSScanners.Add(scan);
            await _context.SaveChangesAsync();

            TempData["ScanResult"] = JsonSerializer.Serialize(result);
            TempData["JobTitle"] = job.JobRole;
            TempData["ResumeName"] = resume.OriginalFileName;
            TempData["ResumeId"] = resumeId;
            TempData["JobId"] = jobId;

            return RedirectToAction("ScanResult");
        }

        // GET: ATSScanner/ScanResult
        public IActionResult ScanResult()
        {
            if (TempData["ScanResult"] == null)
                return RedirectToAction("Scan");

            var result = JsonSerializer.Deserialize<ATSScanResult>(TempData["ScanResult"].ToString());
            ViewBag.JobTitle = TempData["JobTitle"];
            ViewBag.ResumeName = TempData["ResumeName"];
            ViewBag.ResumeId = TempData["ResumeId"];
            ViewBag.JobId = TempData["JobId"];

            return View("ScanResult", result);
        }

        // GET: ATSScanner/History
        public async Task<IActionResult> History()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var scanHistory = await _context.ATSScanners
                .Include(s => s.Resume)
                .Include(s => s.JobRequirement)
                .ThenInclude(j => j.JobDescription)
                .Where(s => s.Resume.UserId == userId)
                .OrderByDescending(s => s.ScannedAt)
                .ToListAsync();

            return View("History", scanHistory);
        }
    }
}