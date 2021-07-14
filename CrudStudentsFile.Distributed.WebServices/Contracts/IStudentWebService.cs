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
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IStudentWebService
    {
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddStudent", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        int AddStudent(Student student);

        [OperationContract]
        [WebInvoke(Method = "PUT", UriTemplate = "/UpdateStudent", ResponseFormat = WebMessageFormat.Json)]
        int UpdateStudent(Student student);

        [OperationContract]
        [WebInvoke(Method = "DELETE", UriTemplate = "/DeleteStudent/{studentId}", ResponseFormat = WebMessageFormat.Json)]
        int DeleteStudent(string studentId);

        [OperationContract]
        [WebInvoke(Method = "GET", UriTemplate = "/GetStudentById/{studentId}", ResponseFormat = WebMessageFormat.Json)]
        int GetStudentById(string studentId);

        [OperationContract]
        [WebInvoke(Method = "GET", UriTemplate = "/GetStudents", ResponseFormat = WebMessageFormat.Json)]
        List<Student> GetStudents();
    }
}
