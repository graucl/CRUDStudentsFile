using CrudStudentsFile.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace CrudStudentsFile.Distributed.WebServices
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
    // NOTE: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione Service1.svc o Service1.svc.cs en el Explorador de soluciones e inicie la depuración.
    public class StudentWebService : IStudentWebService
    {
        public int AddStudent(Student student)
        {
            throw new NotImplementedException();
        }

        public int DeleteStudent(string studentId)
        {
            throw new NotImplementedException();
        }

        public int GetStudentById(string studentId)
        {
            throw new NotImplementedException();
        }

        public List<Student> GetStudents()
        {
            throw new NotImplementedException();
        }

        public int UpdateStudent(Student student)
        {
            throw new NotImplementedException();
        }
    }
}
