using ContosoUniversity.Domain.Repositories;
using ContosoUniversity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Infrastructure.Repositories
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly ContosoDbContext _context;
        public UnitOfWork(ContosoDbContext context)
        {
            _context = context;
            StudentRepository = new StudentRepository(_context);
        }

        public IStudentRepository StudentRepository { get; }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _context.SaveChangesAsync(ct);
        }
    }
}
