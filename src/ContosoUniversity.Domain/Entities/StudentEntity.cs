using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Domain.Entities
{
    public sealed class StudentEntity
    {
        public int Id { get; private set; }
        public string LastName { get; private set; } = default!;
        public string FirstMidName { get; private set; } = default!;
        public DateTime EnrollmentDate { get; private set; }
        
        public StudentEntity(string lastName, string firstMidName, DateTime enrollmentDate)
        {
            LastName = lastName;
            FirstMidName = firstMidName;
            EnrollmentDate = enrollmentDate;
        }

        private StudentEntity()
        {

        }
    }
}
