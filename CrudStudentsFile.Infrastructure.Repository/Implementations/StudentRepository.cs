using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace CrudStudentsFile.Infrastructure.Repository.Implementations
{
    public class StudentRepository : IStudentRepository<Student>
    {
        public Student Add(Student model)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Student> GetAll()
        {
            throw new NotImplementedException();
        }

        public Student GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Student Update(Student model)
        {
            throw new NotImplementedException();
        }
    }
}
