using System.ComponentModel.DataAnnotations;

namespace AI_based_Resume_Skill_Gap_Analyzer.ViewModels
{
    public class JobCreateViewModel
    {
        [Required(ErrorMessage = "Job title is required.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(200)]
        public string? CompanyName { get; set; }

        public string? Description { get; set; }

        [StringLength(200)]
        public string? JobRole { get; set; }

        public string ExperienceLevel { get; set; } = "Fresher";

        [StringLength(200)]
        public string? Company { get; set; }

        public int OpeningCount { get; set; } = 1;

        [Required(ErrorMessage = "Required skills are required.")]
        public string RequiredSkills { get; set; } = string.Empty;
    }
}
