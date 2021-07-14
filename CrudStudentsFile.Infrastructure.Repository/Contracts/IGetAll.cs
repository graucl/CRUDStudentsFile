using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Infrastructure.Repository.Contracts
{
    public interface IGetAll<T>
    {
        List<T> GetAll();
    }
}
