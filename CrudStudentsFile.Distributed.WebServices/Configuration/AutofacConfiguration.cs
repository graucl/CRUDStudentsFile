using Autofac;
using CrudStudentsFile.Application.Services.AutofacModules;
using CrudStudentsFile.Application.Services.Contracts;
using CrudStudentsFile.Application.Services.Implementations;
using CrudStudentsFile.Distributed.WebServices.Contracts;
using CrudStudentsFile.Domain.Entities;

namespace CrudStudentsFile.Distributed.WebServices.Configuration
{
    public static class AutofacConfiguration
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            builder.RegisterModule(new ApplicationModule());

            // register types
            builder.RegisterType<StudentWebService>().As<IStudentWebService>().InstancePerDependency();
            builder.RegisterType<StudentAppService>().As<IStudentAppService<Student>>().InstancePerDependency();

            // build container
            return builder.Build();
        }
    }
}