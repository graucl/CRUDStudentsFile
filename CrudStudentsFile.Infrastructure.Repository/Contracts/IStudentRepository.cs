using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Infrastructure.Repository.Contracts
{
    public interface IStudentRepository<Student> : IAdd<Student>, IUpdate<Student>, IDelete, IGetById<Student>, IGetAll<Student>
    {
    }
}
