using ContosoUniversity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Domain.Repositories
{
    public interface IStudentRepository : IRepository<StudentEntity>
    {
       
    }
}
