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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> entity)
        {
            entity.ToTable("Student");
            entity.HasKey(x => x.Id).HasName("PK_Student").IsClustered();
            entity.Property(x => x.FullName).HasMaxLength(255).IsRequired();
            entity.HasIndex(x => x.FullName).IsUnique();
            entity.HasIndex(x => x.Grade);
            entity.Property(x => x.Grade).HasConversion<string>().HasMaxLength(255).IsRequired();
            entity.Property(x => x.ActivityPattern).HasDefaultValue("Inactive").HasMaxLength(255).IsRequired();

            var students = new List<Student>();
            var grades = new[] { Grade.GradeK, Grade.Grade1, Grade.Grade2, Grade.Grade3, Grade.Grade4, Grade.Grade5, 
                Grade.Grade6, Grade.Grade7, Grade.Grade8, Grade.Grade9, Grade.Grade10, Grade.Grade11, Grade.Grade12 };
            var activityPattern = new[] { "Dailyactive", "Sporadic", "Inactive" };
            for (int i = 1; i <= 1100; i++)
            {
                var grade = grades[i % grades.Length];
                var activity = activityPattern[i % activityPattern.Length];
                students.Add(new Student
                {
                    Id = -i,
                    FullName = $"Student{i}",
                    Grade = grade,
                    ActivityPattern = activity
                });
            }
            entity.HasData(students.ToArray());
        }
    }
}
