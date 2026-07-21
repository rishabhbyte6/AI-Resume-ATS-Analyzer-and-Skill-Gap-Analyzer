using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Services;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
    [Authorize]
    public class ResumeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ResumeParserService _parser;
        private readonly IWebHostEnvironment _env;

        public ResumeController(AppDbContext context, ResumeParserService parser, IWebHostEnvironment env)
        {
            _context = context;
            _parser = parser;
            _env = env;
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a file";
                return RedirectToAction("Upload");
            }

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".pdf" && extension != ".docx")
            {
                TempData["Error"] = "Only PDF and DOCX files allowed";
                return RedirectToAction("Upload");
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                TempData["Error"] = "File size must be less than 5MB";
                return RedirectToAction("Upload");
            }

            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "resumes");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, fileName);
                string extractedText = "";

                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;

                    if (extension == ".pdf")
                        extractedText = _parser.ExtractFromPdf(memoryStream);
                    else
                        extractedText = _parser.ExtractFromDocx(memoryStream);

                    memoryStream.Position = 0;
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await memoryStream.CopyToAsync(fileStream);
                    }
                }

                var resume = new Resume
                {
                    UserId = userId,
                    OriginalFileName = file.FileName,
                    FilePath = $"/uploads/resumes/{fileName}",
                    UploadDate = DateTime.Now,
                    ExtractedText = extractedText
                };

                _context.Resumes.Add(resume);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Resume uploaded successfully!";
                return RedirectToAction("MyResumes");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Upload");
            }
        }

        public async Task<IActionResult> MyResumes()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var resumes = await _context.Resumes
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.UploadDate)
                .ToListAsync();
            return View(resumes);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var resume = await _context.Resumes.FirstOrDefaultAsync(r => r.ResumeId == id && r.UserId == userId);

            if (resume != null)
            {
                var filePath = Path.Combine(_env.WebRootPath, resume.FilePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                _context.Resumes.Remove(resume);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Resume deleted";
            }

            return RedirectToAction("MyResumes");
        }

        // GET: Resume/ExportTextAsPdf/{id}
        // Export the extracted resume text as a styled HTML page (ready to print/export as PDF)
        public async Task<IActionResult> ExportTextAsPdf(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var resume = await _context.Resumes
                .FirstOrDefaultAsync(r => r.ResumeId == id && r.UserId == userId);

            if (resume == null)
            {
                TempData["Error"] = "Resume not found";
                return RedirectToAction("MyResumes");
            }

            // Format the extracted text for display
            var formattedText = string.IsNullOrEmpty(resume.ExtractedText)
                ? "No text could be extracted from this resume. Please upload a valid PDF or DOCX file."
                : resume.ExtractedText;

            // Create HTML content for the PDF
            var htmlContent = $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='utf-8'>
                <title>Resume Export - {resume.OriginalFileName}</title>
                <style>
                    body {{
                        font-family: 'Segoe UI', Arial, sans-serif;
                        padding: 40px;
                        line-height: 1.6;
                        max-width: 900px;
                        margin: 0 auto;
                        color: #333;
                    }}
                    h1 {{
                        color: #2c3e50;
                        border-bottom: 3px solid #3498db;
                        padding-bottom: 10px;
                        margin-bottom: 20px;
                    }}
                    .header {{
                        text-align: center;
                        margin-bottom: 30px;
                        border-bottom: 1px solid #e0e0e0;
                        padding-bottom: 20px;
                    }}
                    .header h1 {{
                        border-bottom: none;
                        margin-bottom: 10px;
                    }}
                    .resume-info {{
                        background-color: #f8f9fa;
                        padding: 15px;
                        border-radius: 8px;
                        margin-bottom: 25px;
                    }}
                    .resume-info p {{
                        margin: 5px 0;
                    }}
                    .content {{
                        white-space: pre-wrap;
                        word-wrap: break-word;
                        background-color: white;
                        padding: 20px;
                        border-radius: 8px;
                        border: 1px solid #e0e0e0;
                    }}
                    .footer {{
                        margin-top: 40px;
                        text-align: center;
                        font-size: 12px;
                        color: #7f8c8d;
                        border-top: 1px solid #e0e0e0;
                        padding-top: 20px;
                    }}
                    @media print {{
                        body {{
                            padding: 20px;
                        }}
                        .btn-print {{
                            display: none;
                        }}
                    }}
                </style>
            </head>
            <body>
                <div style='text-align: right; margin-bottom: 20px;'>
                    <button onclick='window.print()' class='btn-print' style='padding: 8px 16px; background: #3498db; color: white; border: none; border-radius: 5px; cursor: pointer;'>
                        🖨️ Print / Save as PDF
                    </button>
                </div>
                
                <div class='header'>
                    <h1>📄 Resume Export</h1>
                </div>
                
                <div class='resume-info'>
                    <p><strong>📁 File Name:</strong> {resume.OriginalFileName}</p>
                    <p><strong>📅 Upload Date:</strong> {resume.UploadDate:dddd, MMMM dd, yyyy 'at' hh:mm tt}</p>
                    <p><strong>📊 Text Length:</strong> {formattedText.Length:N0} characters</p>
                    <p><strong>🔗 Source:</strong> ResumeAI Skill Gap Analyzer</p>
                </div>
                
                <h3>📝 Extracted Resume Text</h3>
                <div class='content'>
                    {System.Text.RegularExpressions.Regex.Replace(formattedText, @"\n", "<br/>")}
                </div>
                
                <div class='footer'>
                    <p>Generated by ResumeAI Skill Gap Analyzer</p>
                    <p>&copy; {DateTime.Now.Year} ResumeAI - All Rights Reserved</p>
                </div>
            </body>
            </html>";

            // Return as HTML that can be printed/saved as PDF
            return Content(htmlContent, "text/html");
        }
    }
}