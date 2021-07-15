using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Application.Services.Contracts
{
    public interface IAdd<T>
    {
        T Add(T model);
    }
}
