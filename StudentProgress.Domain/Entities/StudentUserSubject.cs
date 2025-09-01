using StudentProgress.Domain.Entities.BaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Domain.Entities
{
    public class StudentUserSubject : BaseEntity<int>
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
        public StudentProgresses StudentProgresses { get; set; }
        public StudentUserSubject() { }
    }
}
