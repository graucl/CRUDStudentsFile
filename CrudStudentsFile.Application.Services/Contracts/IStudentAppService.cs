using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Application.Services.Contracts
{
    public interface IStudentAppService<Student> : IAdd<Student>, IUpdate<Student>, IDelete, IGetById<Student>, IGetAll<Student>
    {
        int GetAge(DateTime date);
    }
}
