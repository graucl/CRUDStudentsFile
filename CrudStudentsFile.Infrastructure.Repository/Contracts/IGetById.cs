using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Infrastructure.Repository.Contracts
{
    public interface IGetById<T>
    {
        T GetById(int id);
    }
}
