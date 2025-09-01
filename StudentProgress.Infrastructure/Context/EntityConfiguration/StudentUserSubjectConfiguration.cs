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
    public class StudentUserSubjectConfiguration : IEntityTypeConfiguration<StudentUserSubject>
    {
        public void Configure (EntityTypeBuilder<StudentUserSubject> entity)
        {
            entity.ToTable("StudentUserSubject");
            entity.HasKey(sus => sus.Id).HasName("PK_StudentUserSubject").IsClustered();
            entity.HasIndex(sus => sus.StudentId);
            entity.HasOne(sus => sus.Student)
                .WithMany(sus => sus.StudentUserSubjects)
                .HasForeignKey(sus => sus.StudentId).HasConstraintName("FK_StudentUserSubjects_Student");
            entity.HasIndex(sus => sus.SubjectId);
            entity.HasOne(sus => sus.Subject)
                .WithMany(sus => sus.StudentUserSubjects)
                .HasForeignKey(sus => sus.SubjectId).HasConstraintName("FK_StudentUserSubjects_Subject");
            entity.HasIndex(sus => sus.UserId);
            entity.HasOne(sus => sus.User)
                .WithMany(sus => sus.StudentUserSubjects)
                .HasForeignKey(sus => sus.UserId).HasConstraintName("FK_StudentUserSubjects_User");

            var studentUserSubject = new List<StudentUserSubject>();
            int idCounter = -1;
            for (int i = 1; i <= 275; i++)
            {
                var subjectId = new[] { 1, 2, 3, 4 };
                var teacherId = new[] { 3, 4, 5, 6 };
                studentUserSubject.AddRange(
                    new StudentUserSubject { Id = idCounter--, StudentId = -i, SubjectId = subjectId[0], UserId = teacherId[0] },
                    new StudentUserSubject { Id = idCounter--, StudentId = -i, SubjectId = subjectId[1], UserId = teacherId[1] },
                    new StudentUserSubject { Id = idCounter--, StudentId = -i, SubjectId = subjectId[2], UserId = teacherId[2] },
                    new StudentUserSubject { Id = idCounter--, StudentId = -i, SubjectId = subjectId[3], UserId = teacherId[3] }
                    ); 
            }
            entity.HasData(studentUserSubject.ToArray());
        }
    }
}
