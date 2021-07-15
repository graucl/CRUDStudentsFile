using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Application.Services.Contracts
{
    public interface IUpdate<T>
    {
        T Update(T model);
    }
}
