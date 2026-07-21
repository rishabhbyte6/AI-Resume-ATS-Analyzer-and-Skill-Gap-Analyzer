using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using System.Text.RegularExpressions;

namespace AI_based_Resume_Skill_Gap_Analyzer.Services
{
    public class ResumeParserService
    {
        public string ExtractFromPdf(Stream pdfStream)
        {
            try
            {
                using (var reader = new PdfReader(pdfStream))
                using (var pdfDoc = new PdfDocument(reader))
                {
                    var text = new StringBuilder();
                    for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                    {
                        var strategy = new LocationTextExtractionStrategy();
                        var pageText = PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i), strategy);
                        text.AppendLine(pageText);
                    }
                    return CleanText(text.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PDF Error: {ex.Message}");
                return string.Empty;
            }
        }

        public string ExtractFromDocx(Stream docxStream)
        {
            try
            {
                using (var wordDoc = WordprocessingDocument.Open(docxStream, false))
                {
                    var text = new StringBuilder();
                    var body = wordDoc.MainDocumentPart.Document.Body;

                    foreach (var paragraph in body.Elements<Paragraph>())
                    {
                        foreach (var run in paragraph.Elements<Run>())
                        {
                            foreach (var textElement in run.Elements<Text>())
                            {
                                text.Append(textElement.Text + " ");
                            }
                        }
                        text.AppendLine();
                    }
                    return CleanText(text.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DOCX Error: {ex.Message}");
                return string.Empty;
            }
        }

        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = Regex.Replace(text, @"\s+", " ");
            return text.Trim();
        }
    }
}