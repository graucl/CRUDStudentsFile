using CrudStudentsFile.Infrastructure.Repository.Implementations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CrudStudentsFile.Infrastructure.Repository.Contracts;
using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Integration.Tests.Implementations;
using CrudStudentsFile.Infrastructure.Repository.Integration.Tests.AutofacModule;
using System;

namespace CrudStudentsFile.Infrastructure.Repository.Implementations.Integration.Tests
{
    [TestClass()]
    public class StudentRepositoryTests : IoCSupportedTest<RepositoryModuleTest>
    {
        private IStudentRepository<Student> _studentRepository = null;

        [TestInitialize]
        public void SetUp()
        {
            _studentRepository = Resolve<IStudentRepository<Student>>();
        }

        [TestMethod()]
        public void AddTest()
        {
            Student student = new Student
            {
                StudentId = 1,
                Name = "Lluís",
                Surname = "Grau",
                Birthday = DateTime.Today

            };
            Assert.IsTrue(_studentRepository.Add(student) != null);
        }

        [TestMethod()]
        public void DeleteTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void GetAllTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void GetByIdTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void UpdateTest()
        {
            Assert.Fail();
        }
    }
}