using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Infrastructure.Repository.Contracts
{
    public interface IDelete
    {
        bool Delete(int id);
    }
}
