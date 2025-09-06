using ContosoUniversity.Application.DTOs;
using ContosoUniversity.Application.Interfaces;
using ContosoUniversity.Application.Mapper;
using ContosoUniversity.Domain.Entities;
using ContosoUniversity.Domain.Repositories;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Application.Services
{
    internal class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly IUnitOfWork _uow;
        public StudentService(IUnitOfWork uow)
        {
            _uow = uow;
            _repo = _uow.StudentRepository;
        }
        public async Task<StudentDto> AddAsync(StudentDto student)
        {
            var newEntity = new StudentEntity(student.LastName, student.FirstMidName, student.EnrollmentDate);
            await _repo.AddAsync(newEntity);
            await _uow.SaveChangesAsync();
            return newEntity.ToDto();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student is null) return;

            _repo.Delete(student);
            await _uow.SaveChangesAsync();
        }

        public Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            return (await _repo.GetByIdAsync(id))?.ToDto();
        }

        public async Task UpdateAsync(int id, StudentDto student)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                return;

            _repo.Update(data);
            await _uow.SaveChangesAsync();
        }
    }
}
