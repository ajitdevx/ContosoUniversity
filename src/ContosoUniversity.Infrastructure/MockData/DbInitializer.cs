using ContosoUniversity.Domain.Entities;
using ContosoUniversity.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Infrastructure.MockData
{
    internal static class DbInitializer
    {
        public static void Initialize(ContosoDbContext context)
        {
            // To Automatically Create Database
            //context.Database.EnsureCreated();

            // Look for any students.
            if (context.Set<StudentEntity>().Any())
            {
                return;   // DB has been seeded
            }

            var students = new StudentEntity[]
            {
            new StudentEntity("Alexander", "Carson", DateTime.Parse("2005-09-01")),
            new StudentEntity("Alonso", "Meredith", DateTime.Parse("2002-09-01")),
            new StudentEntity("Anand", "Arturo", DateTime.Parse("2003-09-01")),
            new StudentEntity("Barzdukas", "Gytis", DateTime.Parse("2002-09-01")),
            new StudentEntity("Li", "Yan", DateTime.Parse("2002-09-01")),
            new StudentEntity("Justice", "Peggy", DateTime.Parse("2001-09-01")),
            new StudentEntity("Norman", "Laura", DateTime.Parse("2003-09-01")),
            new StudentEntity("Olivetto", "Nino", DateTime.Parse("2005-09-01")),
            };

            context.AddRange(students);
            context.SaveChanges();

            var courses = new CourseEntity[]
            {
            new CourseEntity { Id = 1050, Title = "Chemistry", Credits = 3 },
            new CourseEntity { Id = 4022, Title = "Microeconomics", Credits = 3 },
            new CourseEntity { Id = 4041, Title = "Macroeconomics", Credits = 3 },
            new CourseEntity { Id = 1045, Title = "Calculus", Credits = 4 },
            new CourseEntity { Id = 3141, Title = "Trigonometry", Credits = 4 },
            new CourseEntity { Id = 2021, Title = "Composition", Credits = 3 },
            new CourseEntity { Id = 2042, Title = "Literature", Credits = 4 },
            };

            context.AddRange(courses);
            context.SaveChanges();

            var enrollments = new EnrollmentEntity[]
            {
            new EnrollmentEntity { StudentId = 1, CourseId = 1050, Grade = Grades.A },
            new EnrollmentEntity { StudentId = 1, CourseId = 4022, Grade = Grades.C },
            new EnrollmentEntity { StudentId = 1, CourseId = 4041, Grade = Grades.B },
            new EnrollmentEntity { StudentId = 2, CourseId = 1045, Grade = Grades.B },
            new EnrollmentEntity { StudentId = 2, CourseId = 3141, Grade = Grades.E },
            new EnrollmentEntity { StudentId = 2, CourseId = 2021, Grade = Grades.E },
            new EnrollmentEntity { StudentId = 3, CourseId = 1050 },
            new EnrollmentEntity { StudentId = 4, CourseId = 1050 },
            new EnrollmentEntity { StudentId = 4, CourseId = 4022, Grade = Grades.E },
            new EnrollmentEntity { StudentId = 5, CourseId = 4041, Grade = Grades.C },
            new EnrollmentEntity { StudentId = 6, CourseId = 1045 },
            new EnrollmentEntity { StudentId = 7, CourseId = 3141, Grade = Grades.A },
            };

            context.AddRange(enrollments);
            context.SaveChanges();
        }
    }

}
