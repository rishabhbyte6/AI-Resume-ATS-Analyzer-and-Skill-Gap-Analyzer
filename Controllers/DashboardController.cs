using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AI_based_Resume_Skill_Gap_Analyzer.Data;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}