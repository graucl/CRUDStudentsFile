using CrudStudentsFile.Application.Services.Contracts;
using CrudStudentsFile.Distributed.WebServices.Contracts;
using CrudStudentsFile.Domain.Entities;
using System;
using System.Collections.Generic;

namespace CrudStudentsFile.Distributed.WebServices
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
    // NOTE: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione Service1.svc o Service1.svc.cs en el Explorador de soluciones e inicie la depuración.
    public class StudentWebService : IStudentWebService
    {
        private readonly IStudentAppService<Student> _studentAppService;

        public StudentWebService()
        {

        }

        public StudentWebService(IStudentAppService<Student> studentAppService)
        {
            this._studentAppService = studentAppService;
        }

        public int AddStudent(Student student)
        {
            return _studentAppService.Add(student);
        }

        public int DeleteStudent(string id)
        {
            return _studentAppService.Delete(Convert.ToInt32(id));
        }

        public int GetStudentById(string id)
        {
            return _studentAppService.GetById(Convert.ToInt32(id));
        }

        public List<Student> GetStudents()
        {
            return _studentAppService.GetAll();
        }

        public int UpdateStudent(Student student)
        {
            return _studentAppService.Update(student);
        }
    }
}
