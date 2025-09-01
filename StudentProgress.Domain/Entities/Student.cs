using StudentProgress.Domain.Entities.BaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Domain.Entities
{
    public class Student : BaseEntity<int>
    {
        public string FullName { get; set; } = null!;
        public Grade Grade { get; set; }
        public string ActivityPattern { get; set; } = null!;
        public List<StudentUserSubject> StudentUserSubjects { get; set; }
        public Student() { }
    }
    public enum Grade
    {
        GradeK,
        Grade1,
        Grade2,
        Grade3,
        Grade4,
        Grade5,
        Grade6,
        Grade7,
        Grade8,
        Grade9,
        Grade10,
        Grade11,
        Grade12
    }
}
