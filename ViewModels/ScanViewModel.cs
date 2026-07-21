using System.Collections.Generic;
using AI_based_Resume_Skill_Gap_Analyzer.Models;

namespace AI_based_Resume_Skill_Gap_Analyzer.ViewModels
{
    public class ScanViewModel
    {
        public int ResumeId { get; set; }

        public int JobReqId { get; set; }

        // User manually enters job description
        public string JobDescription { get; set; } = string.Empty;

        public List<Resume>? Resumes { get; set; }

        public List<JobRequirement>? JobRequirements { get; set; }
    }
}