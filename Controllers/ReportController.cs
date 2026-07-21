using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AI_based_Resume_Skill_Gap_Analyzer.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Download(
            string ats,
            string feedback,
            string skills,
            string missing,
            string courses,
            string candidate)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            candidate = string.IsNullOrEmpty(candidate)
                ? "Candidate"
                : candidate.Replace(".pdf", "").Replace(".docx", "");

            var currentDate = DateTime.Now.ToString("dd MMM yyyy, hh:mm tt");

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);

                    page.Content().Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Text("Resume Final Analysis Report")
                            .FontSize(20)
                            .Bold()
                            .FontColor(Colors.Blue.Darken2);

                        col.Item().Text($"Candidate Name: {candidate}")
                            .FontSize(14);

                        col.Item().Text($"Generated On: {currentDate}")
                            .FontSize(12);

                        col.Item().LineHorizontal(1);

                        col.Item().Text($"ATS Score: {ats}%")
                            .FontSize(16)
                            .Bold()
                            .FontColor(Colors.Green.Darken2);

                        col.Item().Text($"Skills Found: {skills}");

                        col.Item().Text($"Missing Skills: {missing}");

                        col.Item().Text($"Recommended Courses: {courses}");

                        col.Item().Text($"Feedback: {feedback}");

                        col.Item().LineHorizontal(1);

                        col.Item().Text("AI-based Resume Skill Gap Analyzer")
                            .FontSize(10)
                            .Italic()
                            .FontColor(Colors.Grey.Darken1);
                    });
                });
            });

            var bytes = pdf.GeneratePdf();

            return File(bytes, "application/pdf", "Resume_Final_Report.pdf");
        }
    }
}