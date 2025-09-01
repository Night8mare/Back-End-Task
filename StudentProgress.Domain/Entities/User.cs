using StudentProgress.Domain.Entities.BaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Domain.Entities
{
    public class User : BaseEntity<int>
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role {  get; set; }
        public List<StudentUserSubject> StudentUserSubjects { get; set; }
        public User() { }
    }
}
