using StudentProgress.Domain.Entities.BaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Domain.Entities
{
    public class StudentProgresses : BaseEntity<int>
    {
        public int StudentUserSubjectId { get; set; }
        public StudentUserSubject StudentUserSubject { get; set; }
        public float CompletionPercentage { get; set; }
        public float PerformanceScore { get; set; }
        public float TimeSpentHours { get; set; }
        public float AssignmentCompletionRate { get; set; }
        public float AssessmentScore { get; set; }
        public DateTime LastActivityDate { get; set; }
        public StudentProgresses() { }
    }
}
