using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
    [Authorize]
    public class JobController : Controller
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobDescription jobDescription, JobRequirement jobRequirement)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(jobDescription.Title))
                {
                    TempData["Error"] = "Job Title is required.";
                    return View("Index");
                }

                if (string.IsNullOrWhiteSpace(jobDescription.Description))
                {
                    TempData["Error"] = "Job Description is required.";
                    return View("Index");
                }

                if (string.IsNullOrWhiteSpace(jobRequirement.JobRole))
                {
                    TempData["Error"] = "Job Role is required.";
                    return View("Index");
                }

                if (string.IsNullOrWhiteSpace(jobRequirement.RequiredSkill))
                {
                    TempData["Error"] = "Required Skills are required.";
                    return View("Index");
                }

                // Set default values for NOT NULL columns
                if (string.IsNullOrEmpty(jobRequirement.ParsedData))
                    jobRequirement.ParsedData = "";

                if (string.IsNullOrEmpty(jobRequirement.Company))
                    jobRequirement.Company = jobDescription.CompanyName ?? "";

                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var success = await _jobService.CreateJobAsync(jobDescription, jobRequirement, userId);

                if (success)
                {
                    TempData["Success"] = "✅ Job description added successfully! It is now available in the scanner.";
                    return RedirectToAction("Scan", "ATSScanner");
                }

                TempData["Error"] = "Failed to save job. Please try again.";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return View("Index");
        }
    }
}