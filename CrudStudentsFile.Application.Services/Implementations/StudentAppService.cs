using CrudStudentsFile.Application.Services.Contracts;
using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace CrudStudentsFile.Application.Services.Implementations
{
    public class StudentAppService : IStudentAppService<Student>
    {
        private readonly IStudentRepository<Student> _studentRepository;

        public StudentAppService(IStudentRepository<Student> studentRepository)
        {
            this._studentRepository = studentRepository;

            var relativePath = ConfigurationManager.AppSettings.Get("TxtFile");
            var txtFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            if (!File.Exists(txtFile))
            {
                File.Create(txtFile).Close();
            }
        }

        public Student Add(Student model)
        {
            model.Age = GetAge(model.Birthday);
            return _studentRepository.Add(model);
        }

        public bool Delete(int id)
        {
            return _studentRepository.Delete(id);
        }

        public int GetAge(DateTime date)
        {
            DateTime zeroTime = new DateTime(1, 1, 1);
            TimeSpan span = DateTime.Now - date;
            int age = (zeroTime + span).Year - 1;

            return age;
        }

        public List<Student> GetAll()
        {
            return _studentRepository.GetAll();
        }

        public Student GetById(int id)
        {
            return _studentRepository.GetById(id);
        }

        public Student Update(Student model)
        {
            return _studentRepository.Update(model);
        }
    }
}
