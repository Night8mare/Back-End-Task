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
    public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> entity)
        {
            entity.ToTable("Subject");
            entity.HasKey(x => x.Id).HasName("Pk_Subject").IsClustered();
            entity.Property(x => x.SubjectName).HasMaxLength(255).IsRequired();
            entity.HasIndex(x => x.SubjectName).IsUnique();

            var subjects = new List<Subject>();
            var subject = new[] { "Math", "Reading", "Science", "Social Studies" };
            for (int i = 1; i <= 4; i++)
            {
                subjects.Add(new Subject
                {
                    Id = i,
                    SubjectName = subject[i-1]
                });
            }
            entity.HasData(subjects.ToArray());
        }
    }
}
