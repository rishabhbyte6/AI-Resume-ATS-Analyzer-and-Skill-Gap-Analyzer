using AI_based_Resume_Skill_Gap_Analyzer.Data;
using AI_based_Resume_Skill_Gap_Analyzer.Models;
using AI_based_Resume_Skill_Gap_Analyzer.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class ResumeService : IResumeService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedExtensions = { ".pdf", ".docx", ".doc" };
        private const long MaxFileSize = 5 * 1024 * 1024;

        public ResumeService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ Get Resume By Id
        public async Task<Resume> GetByIdAsync(int id)
        {
            return await _context.Resumes
                .FirstOrDefaultAsync(r => r.ResumeId == id);
        }

        // ✅ Upload Resume
        public async Task<(bool Success, string Error)> UploadAsync(IFormFile file, int userId)
        {
            if (file == null || file.Length == 0)
                return (false, "Please select a file.");

            if (file.Length > MaxFileSize)
                return (false, "File size must not exceed 5 MB.");

            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!AllowedExtensions.Contains(ext))
                return (false, "Only PDF and Word files (.pdf, .doc, .docx) are allowed.");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "resumes");
            Directory.CreateDirectory(uploadsFolder);

            var safeFileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, safeFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // ✅ Extract text immediately after upload
            var extractedText = ExtractText($"/uploads/resumes/{safeFileName}");

            // ✅ Debug terminal output
            Console.WriteLine("===== EXTRACTED TEXT START =====");
            Console.WriteLine(extractedText);
            Console.WriteLine("===== EXTRACTED TEXT END =====");

            _context.Resumes.Add(new Resume
            {
                UserId = userId,
                OriginalFileName = Path.GetFileName(file.FileName),
                FilePath = $"/uploads/resumes/{safeFileName}",
                UploadDate = DateTime.UtcNow,
                ExtractedText = extractedText
            });

            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }

        // ✅ Get All User Resumes
        public async Task<List<Resume>> GetByUserAsync(int userId)
        {
            return await _context.Resumes
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.UploadDate)
                .ToListAsync();
        }

        // ✅ Delete Resume
        public async Task<bool> DeleteAsync(int resumeId, int userId)
        {
            var resume = await _context.Resumes
                .FirstOrDefaultAsync(r => r.ResumeId == resumeId && r.UserId == userId);

            if (resume == null)
                return false;

            var fullPath = Path.Combine(
                _env.WebRootPath,
                resume.FilePath!.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
            );

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            _context.Resumes.Remove(resume);

            await _context.SaveChangesAsync();

            return true;
        }

        // ✅ Extract Resume Text
        public string ExtractText(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(
                    _env.WebRootPath,
                    filePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
                );

                if (!File.Exists(fullPath))
                    return string.Empty;

                var ext = Path.GetExtension(fullPath).ToLower();

                // ✅ TXT direct read
                if (ext == ".txt")
                    return File.ReadAllText(fullPath);

                // ✅ Basic extraction for PDF/DOC/DOCX
                var bytes = File.ReadAllBytes(fullPath);

                var chars = bytes
                    .Where(b => b >= 32 && b <= 126)
                    .Select(b => (char)b)
                    .ToArray();

                var text = new string(chars);

                // ✅ Clean text
                text = text.Replace("\0", " ")
                           .Replace("\r", " ")
                           .Replace("\n", " ");

                return text;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Extraction Error: " + ex.Message);
                return string.Empty;
            }
        }
    }
}