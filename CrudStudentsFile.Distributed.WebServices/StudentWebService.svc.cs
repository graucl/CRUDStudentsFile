using CrudStudentsFile.Application.Services.Contracts;
using CrudStudentsFile.Distributed.WebServices.Contracts;
using CrudStudentsFile.Domain.Entities;
using log4net;
using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace CrudStudentsFile.Distributed.WebServices
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
    // NOTE: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione Service1.svc o Service1.svc.cs en el Explorador de soluciones e inicie la depuración.
    public class StudentWebService : IStudentWebService
    {
        private readonly IStudentAppService<Student> _studentAppService;
        private readonly ILog _log;

        public StudentWebService()
        {

        }

        public StudentWebService(IStudentAppService<Student> studentAppService, ILog log)
        {
            this._studentAppService = studentAppService;
            this._log = log;
        }

        public Student AddStudent(Student student)
        {
            try
            {
               var result = _studentAppService.Add(student);
               return result;
            }
            catch (FaultException Ex)
            {
                _log.Error("Error: " + Ex.Message);
                throw new FaultException(Ex.ToString());
            }
        }

        public bool DeleteStudent(string id)
        {
            try
            {
                var result = _studentAppService.Delete(Convert.ToInt32(id));
                return result;
            }
            catch (FaultException Ex)
            {
                _log.Error("Error: " + Ex.Message);
                throw new FaultException(Ex.ToString());
            }
        }

        public Student GetStudentById(string id)
        {
            _log.Error("erqwerqwreq");

            try
            {
                var result = _studentAppService.GetById(Convert.ToInt32(id));
                return result;
            }
            catch (FaultException Ex)
            {
                _log.Error("Error: " + Ex.Message);
                throw new FaultException(Ex.ToString());
            } 
        }

        public List<Student> GetStudents()
        {
            try
            {
                var result = _studentAppService.GetAll();
                return result;
            }
            catch (FaultException Ex)
            {
                _log.Error("Error: " + Ex.Message);
                throw new FaultException(Ex.ToString());
            }
        }

        public Student UpdateStudent(Student student)
        {
            try
            {
                var result = _studentAppService.Update(student);
                return result;
            }
            catch (FaultException Ex)
            {
                _log.Error("Error: " + Ex.Message);
                throw new FaultException(Ex.ToString());
            }
        }
    }
}
