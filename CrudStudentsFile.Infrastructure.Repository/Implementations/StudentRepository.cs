using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.ServiceModel;

namespace CrudStudentsFile.Infrastructure.Repository.Implementations
{
    public class StudentRepository : IStudentRepository<Student>
    {
        private string txtFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigurationManager.AppSettings.Get("TxtFile"));

        public Student Add(Student model)
        {
            var register = model.StudentId + "," + model.Name + "," + model.Surname + "," + model.Birthday.ToString("dd-MM-yyyy") + "," + model.Age;
            File.AppendAllText(txtFile, register + Environment.NewLine);
            return GetById(model.StudentId);
        }

        public bool Delete(int id)
        {
            string[] lines = File.ReadAllLines(txtFile);
            using (var sw = new StreamWriter(txtFile))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    var parameters = lines[i].Split(',');
                    if (id.ToString() != parameters[0])
                    {
                        sw.WriteLine(lines[i]);
                    }
                }
            }

            var student = GetById(id);

            if (student == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<Student> GetAll()
        {
            var listStudents = new List<Student>();
            var line = "";
            using (StreamReader sr = new StreamReader(txtFile))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    var parameters = line.Split(',');

                    var student = new Student(Convert.ToInt32(parameters[0]), parameters[1], parameters[2],
                                            DateTime.Parse(parameters[3]), Convert.ToInt32(parameters[4]));

                    listStudents.Add(student);
                }
            }

            return listStudents;
        }

        public Student GetById(int id)
        {
            Student student = null;
            var line = "";
            using (var sr = new StreamReader(txtFile))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    var parameters = line.Split(',');
                    if (id.ToString() == parameters[0])
                    {
                        student = new Student(Convert.ToInt32(parameters[0]), parameters[1], parameters[2],
                                                DateTime.Parse(parameters[3]), Convert.ToInt32(parameters[4]));
                        break;
                    }
                }
            }

            return student;
        }

        public Student Update(Student model)
        {
            var register = model.StudentId + "," + model.Name + "," + model.Surname + "," + model.Birthday.ToString("dd-MM-yyyy") + "," + model.Age;
            string[] lines = File.ReadAllLines(txtFile);
            using (var sw = new StreamWriter(txtFile))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    var parameters = lines[i].Split(',');
                    if (model.StudentId.ToString() == parameters[0])
                    {
                        sw.WriteLine(register);
                    }
                    else
                    {
                        sw.WriteLine(lines[i]);
                    }
                }
            }

            return GetById(model.StudentId);
        }
    }
}
