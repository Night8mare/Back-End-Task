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
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            entity.ToTable("User");
            entity.HasKey(t => t.Id).HasName("PK_User").IsClustered();
            entity.Property(t => t.UserName).IsRequired().HasMaxLength(255);
            entity.Property(t => t.Password).IsRequired().HasMaxLength(255);
            entity.Property(t => t.Role).IsRequired().HasMaxLength(255)
                .HasDefaultValue("Admin");
            entity.HasIndex(u => u.UserName).IsUnique();

            var users = new List<User>();
            var usernames = new[] { "admin1", "admin2", "teacher1", "teacher2" , "teacher3", "teacher4"};
            for (int i = 0; i < usernames.Length; i++)
            {
                var user = new User
                {
                    Id = i + 1,
                    UserName = usernames[i],
                    Password = "qwer1234"
                };
                if (usernames[i].Contains("admin"))
                    user.Role = "Admin";
                if (usernames[i].Contains("teacher"))
                    user.Role = "Teacher";
                users.Add(user);
            }
            entity.HasData(users.ToArray());
        }
    }
}
