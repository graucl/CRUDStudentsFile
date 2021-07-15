using CrudStudentsFile.Domain.Entities;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace CrudStudentsFile.Distributed.WebServices.Contracts
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IStudentWebService
    {
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddStudent", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Student AddStudent(Student student);

        [OperationContract]
        [WebInvoke(Method = "PUT", UriTemplate = "/UpdateStudent", ResponseFormat = WebMessageFormat.Json)]
        Student UpdateStudent(Student student);

        [OperationContract]
        [WebInvoke(Method = "DELETE", UriTemplate = "/DeleteStudent/{id}", ResponseFormat = WebMessageFormat.Json)]
        bool DeleteStudent(string id);

        [OperationContract]
        [WebInvoke(Method = "GET", UriTemplate = "/GetStudentById/{id}", ResponseFormat = WebMessageFormat.Json)]
        Student GetStudentById(string id);

        [OperationContract]
        [WebInvoke(Method = "GET", UriTemplate = "/GetStudents", ResponseFormat = WebMessageFormat.Json)]
        List<Student> GetStudents();
    }
}
