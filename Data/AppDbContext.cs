using Microsoft.EntityFrameworkCore;
using AI_based_Resume_Skill_Gap_Analyzer.Models;

namespace AI_based_Resume_Skill_Gap_Analyzer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets for your tables
        public DbSet<User> Users { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<JobDescription> JobDescriptions { get; set; }
        public DbSet<JobRequirement> JobRequirements { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<ATSScanner> ATSScanners { get; set; }
        public DbSet<SkillGapAnalysis> SkillGapAnalyses { get; set; }

        // ADD THESE MISSING DbSets
        public DbSet<MissingSkill> MissingSkills { get; set; }           // ← ADD THIS
        public DbSet<CourseRecommendation> CourseRecommendations { get; set; }  // ← ADD THIS

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<JobRequirement>()
                .HasOne(j => j.JobDescription)
                .WithMany(jd => jd.JobRequirements)
                .HasForeignKey(j => j.JobId);

            modelBuilder.Entity<Resume>()
                .HasOne(r => r.User)
                .WithMany(u => u.Resumes)
                .HasForeignKey(r => r.UserId);

            // Configure unique email for Users
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Configure SkillGapAnalysis relationships
            modelBuilder.Entity<SkillGapAnalysis>()
                .HasOne(s => s.Resume)
                .WithMany(r => r.SkillGapAnalyses)
                .HasForeignKey(s => s.ResumeId);

            modelBuilder.Entity<SkillGapAnalysis>()
                .HasOne(s => s.JobRequirement)
                .WithMany(j => j.SkillGapAnalyses)
                .HasForeignKey(s => s.RequirementId);

            // Configure MissingSkill relationships
            modelBuilder.Entity<MissingSkill>()
                .HasOne(m => m.SkillGapAnalysis)
                .WithMany(s => s.MissingSkillsList)
                .HasForeignKey(m => m.AnalysisId);

            // Configure CourseRecommendation relationships
            modelBuilder.Entity<CourseRecommendation>()
                .HasOne(c => c.MissingSkill)
                .WithMany(m => m.CourseRecommendations)
                .HasForeignKey(c => c.MissingId);

            modelBuilder.Entity<CourseRecommendation>()
                .HasOne(c => c.Course)
                .WithMany(cr => cr.CourseRecommendations)
                .HasForeignKey(c => c.CourseId);
        }
    }
}