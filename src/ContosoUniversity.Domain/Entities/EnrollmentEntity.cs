using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Domain.Entities
{
    public class EnrollmentEntity
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public Grades Grade { get; set; }
    }

    public enum Grades
    {
        A, B, C, D, E
    }
}
