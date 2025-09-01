using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Infrastructure.Context.EntityConfiguration
{
    public class StudentProgressesConfiguration : IEntityTypeConfiguration<StudentProgresses>
    {
        public void Configure(EntityTypeBuilder<StudentProgresses> entity)
        {
            entity.ToTable("StudentProgresses");
            entity.HasKey(sp => sp.Id).HasName("PK_StudentProgresses").IsClustered();
            entity.HasIndex(sp => sp.StudentUserSubjectId).IsUnique();
            entity.HasOne(sp => sp.StudentUserSubject)
                .WithOne(sp => sp.StudentProgresses)
                .HasForeignKey<StudentProgresses>(sp => sp.StudentUserSubjectId).HasConstraintName("FK_StudentProgresses_sus");
            entity.Property(sp => sp.CompletionPercentage)
                .HasColumnType("float")
                .HasMaxLength(255).IsRequired();
            entity.Property(sp => sp.PerformanceScore)
                .HasColumnType("float")
                .HasMaxLength(255).IsRequired();
            entity.Property(sp => sp.TimeSpentHours)
                .HasColumnType("float")
                .HasMaxLength(255).IsRequired();
            entity.Property(sp => sp.AssignmentCompletionRate)
                .HasColumnType("float")
                .HasMaxLength(255).IsRequired();
            entity.Property(sp => sp.AssessmentScore)
                .HasColumnType("float")
                .HasMaxLength(255).IsRequired();
            entity.Property(sp => sp.LastActivityDate)
                .HasColumnType("datetime")
                .HasMaxLength(255).IsRequired();

            var completionPercentages = new[] { 40f, 60f, 80f };
            var performanceScores = new[] { 3f, 6f, 9f };
            var timeSpentHours = new[] { 1f, 2f, 3f };
            var assignmentCompletionRates = new[] { 30f, 60f, 90f };
            var assessmentScores = new[] { 70f, 80f, 90f };

            var studentProgresses = new List<StudentProgresses>();

            for (int i = 1; i <= 1100; i++)
            {
                studentProgresses.Add(new StudentProgresses
                {
                    Id = -i,
                    StudentUserSubjectId = -i,
                    CompletionPercentage = completionPercentages[i % completionPercentages.Length],
                    PerformanceScore = performanceScores[i % performanceScores.Length],
                    TimeSpentHours = timeSpentHours[i % timeSpentHours.Length],
                    AssignmentCompletionRate = assignmentCompletionRates[i % assignmentCompletionRates.Length],
                    AssessmentScore = assessmentScores[i % assessmentScores.Length],
                    LastActivityDate = DateTime.Today.AddDays(-i % 10)
                });
            }
            entity.HasData(studentProgresses.ToArray());
        }
    }
}
