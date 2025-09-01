using StudentProgress.Domain.Entities.BaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Domain.Entities
{
    public class Subject : BaseEntity<int>
    {
        public string SubjectName { get; set; }
        public List<StudentUserSubject> StudentUserSubjects { get; set; }
        public Subject() { }
    }
}
