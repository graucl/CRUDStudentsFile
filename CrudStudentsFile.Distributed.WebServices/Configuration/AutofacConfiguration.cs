using Autofac;
using CrudStudentsFile.Application.Services.AutofacModules;
using CrudStudentsFile.Distributed.WebServices.Contracts;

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

            // build container
            return builder.Build();
        }
    }
}