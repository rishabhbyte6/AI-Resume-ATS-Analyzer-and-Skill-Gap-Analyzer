using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Services;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// ================================================
// REGISTER ALL SERVICES (ADD THIS SECTION)
// ================================================

// Account Services
builder.Services.AddScoped<IAccountService, AccountService>();

// Job Services - THIS IS WHAT YOU NEED!
builder.Services.AddScoped<IJobService, JobService>();  // ← ADD THIS LINE

// Dashboard Services
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Other Services
builder.Services.AddScoped<ATSScannerService>();
builder.Services.AddScoped<ResumeParserService>();
builder.Services.AddScoped<GeminiService>();
builder.Services.AddScoped<CourseRecommendationService>();
builder.Services.AddScoped<ResumeService>();
builder.Services.AddScoped<SkillGapService>();

// HTTP Client for API calls
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();