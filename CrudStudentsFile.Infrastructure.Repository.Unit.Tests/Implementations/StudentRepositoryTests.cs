using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Autofac.Extras.Moq;
using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Contracts;

namespace CrudStudentsFile.Infrastructure.Repository.Implementations.Tests
{
    [TestClass()]
    public class StudentRepositoryTests
    {
        [TestMethod()]
        public void AddTest()
        {
            using (var mock = AutoMock.GetLoose())
            {
                // Arrange - configure the mock 
                Student student = new Student
                {
                    StudentId = 1,
                    Name = "Lluís",
                    Surname = "Grau",
                    Birthday = DateTime.Today

                };

                //Setup
                mock.Mock<IStudentRepository<Student>>().
                    Setup(studentRepository => studentRepository.Add(student)).
                    Returns(student);

                //we create a mocked repository with setup conditions
                var mockedStudentRepository =
                    mock.Create<IStudentRepository<Student>>();

                //Act
                var expectedStudent = mockedStudentRepository.Add(student);

                // Assert
                //verify that GetAll is called one time
                mock.Mock<IStudentRepository<Student>>().
                    Verify(repository => repository.Add(student));

                Assert.IsTrue(student.Equals(expectedStudent));
            }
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
            using (var mock = AutoMock.GetLoose())
            {
                Student student = new Student
                {
                    StudentId = 1,
                    Name = "Lluís",
                    Surname = "Grau",
                    Birthday = DateTime.Today

                };

                mock.Mock<IStudentRepository<Student>>().
                        Setup(studentRepository => studentRepository.Add(student)).
                        Returns(student);

                mock.Mock<IStudentRepository<Student>>().
                        Setup(studentRepository => studentRepository.GetById(student.StudentId)).
                        Returns(student);

                var mockedStudentRepository =
                    mock.Create<IStudentRepository<Student>>();

                var addedStudent = mockedStudentRepository.Add(student);
                var expectedStudent = mockedStudentRepository.GetById(student.StudentId);

                Assert.IsTrue(student.Equals(expectedStudent));
            }
        }

        [TestMethod()]
        public void UpdateTest()
        {
            Assert.Fail();
        }
    }
}