using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;
using AI_based_Resume_Skill_Gap_Analyzer.Models.ViewModels;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
	[Authorize]
	public class ProfileController : Controller
	{
		private readonly IAccountService _accountService;

		public ProfileController(IAccountService accountService)
		{
			_accountService = accountService;
		}

		// GET: Profile/Index
		public async Task<IActionResult> Index()
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
			var user = await _accountService.GetUserByIdAsync(userId);

			if (user == null)
			{
				return RedirectToAction("Login", "Account");
			}

			var model = new ProfileViewModel
			{
				Name = user.Name,
				Email = user.Email
			};

			return View(model);
		}

		// POST: Profile/Update
		[HttpPost]
		public async Task<IActionResult> Update(ProfileViewModel model)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

			if (ModelState.IsValid)
			{
				var success = await _accountService.UpdateProfileAsync(userId, model.Name, model.Email);

				if (success)
				{
					TempData["Success"] = "Profile updated successfully!";
					return RedirectToAction("Index");
				}

				TempData["Error"] = "Email already exists or update failed.";
			}

			return View("Index", model);
		}

		// POST: Profile/ChangePassword
		[HttpPost]
		public async Task<IActionResult> ChangePassword(ProfileViewModel model)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

			if (string.IsNullOrEmpty(model.CurrentPassword) || string.IsNullOrEmpty(model.NewPassword))
			{
				TempData["Error"] = "Please enter current password and new password.";
				return RedirectToAction("Index");
			}

			if (model.NewPassword != model.ConfirmNewPassword)
			{
				TempData["Error"] = "New passwords do not match.";
				return RedirectToAction("Index");
			}

			if (model.NewPassword.Length < 6)
			{
				TempData["Error"] = "New password must be at least 6 characters.";
				return RedirectToAction("Index");
			}

			var success = await _accountService.ChangePasswordAsync(userId, model.CurrentPassword, model.NewPassword);

			if (success)
			{
				TempData["Success"] = "Password changed successfully! Please login again.";
				await HttpContext.SignOutAsync();
				return RedirectToAction("Login", "Account");
			}

			TempData["Error"] = "Current password is incorrect.";
			return RedirectToAction("Index");
		}
	}
}