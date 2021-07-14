using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace CrudStudentsFile.Domain.Entities
{
    [DataContract]
    public class Student
    {
        [DataMember]
        [Required]
        public int StudentId { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Surname { get; set; }

        [DataMember]
        public DateTime Birthday { get; set; }

        [DataMember]
        public int Age { get; set; }

        public Student()
        {

        }

        public Student(int studentId, string name, string surname, DateTime birthday, int age) : this()
        {
            StudentId = studentId;
            Name = name;
            Surname = surname;
            Birthday = birthday;
            Age = age;
        }

        public override bool Equals(object obj)
        {
            return obj is Student student &&
                   StudentId == student.StudentId &&
                   Name == student.Name &&
                   Surname == student.Surname &&
                   Birthday == student.Birthday &&
                   Age == student.Age;
        }

        public override int GetHashCode()
        {
            int hashCode = 1246530625;
            hashCode = hashCode * -1521134295 + StudentId.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Surname);
            hashCode = hashCode * -1521134295 + Birthday.GetHashCode();
            hashCode = hashCode * -1521134295 + Age.GetHashCode();
            return hashCode;
        }
    }
}
