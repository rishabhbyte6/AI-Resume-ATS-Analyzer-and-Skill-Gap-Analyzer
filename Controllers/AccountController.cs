using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Models.ViewModels;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly AppDbContext _context;

        public AccountController(IAccountService accountService, AppDbContext context)
        {
            _accountService = accountService;
            _context = context;
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, userId, role) = await _accountService.LoginAsync(model.Email, model.Password);

            if (success)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(ClaimTypes.Name, model.Email),
                    new Claim(ClaimTypes.Email, model.Email),
                    new Claim(ClaimTypes.Role, role ?? "User")
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(24)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Invalid email or password");
            return View(model);
        }

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var success = await _accountService.RegisterAsync(model.Name, model.Email, model.Password);

            if (success)
            {
                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Email already exists");
            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // ========== FORGOT PASSWORD METHODS ==========

        // GET: Account/ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: Account/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user != null)
            {
                // Generate reset token
                var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                user.PasswordResetToken = token;
                user.TokenExpiry = DateTime.Now.AddHours(1);
                await _context.SaveChangesAsync();

                // For demo, display token in console output
                System.Diagnostics.Debug.WriteLine($"=== PASSWORD RESET TOKEN ===");
                System.Diagnostics.Debug.WriteLine($"Email: {model.Email}");
                System.Diagnostics.Debug.WriteLine($"Token: {token}");
                System.Diagnostics.Debug.WriteLine($"Reset URL: /Account/ResetPassword?email={Uri.EscapeDataString(model.Email)}&token={Uri.EscapeDataString(token)}");
                System.Diagnostics.Debug.WriteLine($"==========================");

                TempData["Success"] = "Password reset link has been sent. (Demo: Check Visual Studio Output window for token)";
            }
            else
            {
                // Don't reveal that user doesn't exist for security reasons
                TempData["Success"] = "If your email is registered, you will receive a password reset link.";
            }

            return RedirectToAction("ForgotPassword");
        }

        // GET: Account/ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                return BadRequest("Invalid password reset request.");
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        // POST: Account/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null || user.PasswordResetToken != model.Token || user.TokenExpiry < DateTime.Now)
            {
                TempData["Error"] = "Invalid or expired reset token. Please request a new password reset.";
                return RedirectToAction("ForgotPassword");
            }

            // Update password (you need the HashPassword method)
            user.Password = HashPassword(model.NewPassword);
            user.PasswordResetToken = null;
            user.TokenExpiry = null;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Password has been reset successfully. Please login with your new password.";
            return RedirectToAction("Login");
        }

        // Helper method to hash password (copy from AccountService or add here)
        private string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}