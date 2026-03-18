using System;
using System.Collections.Generic;
using System.Text;

namespace CrudStudentsFile.Domain.GlobalLog
{
    public interface IVuelingLog
    {
        void Info(string message);

        void Warn(string message);

        void Debug(string message);

        void Error(string message);
    }
}
