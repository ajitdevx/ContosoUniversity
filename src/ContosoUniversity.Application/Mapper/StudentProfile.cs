using ContosoUniversity.Application.DTOs;
using ContosoUniversity.Domain.Entities;

namespace ContosoUniversity.Application.Mapper
{
    public static class StudentMapping
    {
        public static StudentDto ToDto(this StudentEntity e) => new()
        {
            Id = e.Id,
            LastName = e.LastName,
            FirstMidName = e.FirstMidName,
            EnrollmentDate = e.EnrollmentDate,
        };
    }
}