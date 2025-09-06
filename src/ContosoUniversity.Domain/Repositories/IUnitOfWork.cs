using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Domain.Repositories
{
    public interface IUnitOfWork
    {
        IStudentRepository StudentRepository { get; }
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
