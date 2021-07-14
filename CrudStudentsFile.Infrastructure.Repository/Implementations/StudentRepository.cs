using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Contracts;
using System;
using System.Collections.Generic;

namespace CrudStudentsFile.Infrastructure.Repository.Implementations
{
    public class StudentRepository : IStudentRepository<Student>
    {
        public int Add(Student model)
        {
            throw new NotImplementedException();
        }

        public int Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Student> GetAll()
        {
            throw new NotImplementedException();
        }

        public int GetById(int id)
        {
            throw new NotImplementedException();
        }

        public int Update(Student model)
        {
            throw new NotImplementedException();
        }
    }
}
