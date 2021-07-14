using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Application.Services.Contracts
{
    public interface IGetAll<T>
    {
        List<T> GetAll();
    }
}
