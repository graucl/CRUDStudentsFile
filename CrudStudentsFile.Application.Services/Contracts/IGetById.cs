using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Application.Services.Contracts
{
    public interface IGetById<T>
    {
        T GetById(int id);
    }
}
