using System.ComponentModel.DataAnnotations;
using AI_based_Resume_Skill_Gap_Analyzer.Models;

namespace AI_based_Resume_Skill_Gap_Analyzer.ViewModels
{
    public class AnalyzeViewModel
    {
        [Required(ErrorMessage = "Please select a resume.")]
        public int ResumeId { get; set; }

        [Required(ErrorMessage = "Please select a job requirement.")]
        public int RequirementId { get; set; }

        public List<Resume> Resumes { get; set; } = new();
        public List<JobRequirement> JobRequirements { get; set; } = new();
    }
}
