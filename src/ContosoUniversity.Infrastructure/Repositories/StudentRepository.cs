using ContosoUniversity.Domain.Entities;
using ContosoUniversity.Domain.Repositories;
using ContosoUniversity.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Infrastructure.Repositories
{
    internal sealed class StudentRepository : IStudentRepository
    {
        private readonly ContosoDbContext _context;
        public StudentRepository(ContosoDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(StudentEntity entity, CancellationToken ct = default)
        {
            await _context.Students.AddAsync(entity, ct);
        }

        public Task<bool> ExistsAsync(Expression<Func<StudentEntity, bool>> predicate, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<StudentEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Students.FindAsync([id, ct], cancellationToken: ct);
        }

        public void Delete(StudentEntity entity)
        {
            _context.Remove(entity);
        }

        public void Update(StudentEntity entity)
        {
            _context.Update(entity);
        }
    }
}
