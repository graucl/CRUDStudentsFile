using Autofac;
using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Contracts;
using CrudStudentsFile.Infrastructure.Repository.Implementations;

namespace CrudStudentsFile.Application.Services.AutofacModules
{
    public class ApplicationModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder
                .RegisterType<StudentRepository>()
                .As<IStudentRepository<Student>>().InstancePerDependency();

            base.Load(builder);
        }
    }
}
