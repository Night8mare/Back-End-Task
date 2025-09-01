using StudentProgress.Domain.Entities;
using StudentProgress.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Seeding
{
    public static class DbSeeder
    {
        public static void SeedStudents(ApplicationDbContext context)
        {
            if (!context.Students.Any())
            {
                var grades = new[] {
                    Grade.GradeK, Grade.Grade1, Grade.Grade2, Grade.Grade3, Grade.Grade4, Grade.Grade5,
                    Grade.Grade6, Grade.Grade7, Grade.Grade8, Grade.Grade9, Grade.Grade10, Grade.Grade11, Grade.Grade12
                };

                var rnd = new Random();
                var students = new List<Student>();

                for (int i = 1; i <= 1100; i++)
                {
                    var grade = grades[rnd.Next(grades.Length)];
                    students.Add(new Student
                    {
                        Id = -i,
                        FullName = $"Student{i}",
                        Grade = grade,
                        ActivityPattern = "InActive"
                    });
                }

                context.Students.AddRange(students);
                context.SaveChanges();
            }
        }
        public static void SeedSubjects(ApplicationDbContext context)
        {
            if (!context.Subjects.Any())
            {
                var subjects = new List<Subject>();
                var subject = new[] { "Math", "Reading", "Science", "Social Studies" };
                for (int i = 1; i <= 4; i++)
                {
                    subjects.Add(new Subject
                    {
                        Id = i,
                        SubjectName = subject[i - 1]
                    });
                }
                context.Subjects.AddRange(subjects);
                context.SaveChanges();
            }
        }
        public static void SeedUsers(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                var users = new List<User>();
                var usernames = new[] { "admin1", "admin2", "teacher1", "teacher2" ,"teacher3", "teacher4"};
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
                context.Users.AddRange(users);
                context.SaveChanges();
            }
        }
        public static void SeedStudentUserSubject(ApplicationDbContext context)
        {
            if (!context.StudentUserSubject.Any())
            {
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
                context.StudentUserSubject.AddRange(studentUserSubject);
                context.SaveChanges();
            }
        }
        public static void SeedStudentProgresses(ApplicationDbContext context)
        {
            if (!context.StudentProgresses.Any())
            {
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
                context.StudentProgresses.AddRange(studentProgresses);
                context.SaveChanges();
            }
        }
    }
}
