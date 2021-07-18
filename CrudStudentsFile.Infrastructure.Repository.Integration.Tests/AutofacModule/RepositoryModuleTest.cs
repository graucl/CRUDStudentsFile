using Autofac;
using CrudStudentsFile.Domain.Entities;
using CrudStudentsFile.Infrastructure.Repository.Contracts;
using CrudStudentsFile.Infrastructure.Repository.Implementations;

namespace CrudStudentsFile.Infrastructure.Repository.Integration.Tests.AutofacModule
{
    public class RepositoryModuleTest : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder
                .RegisterType<StudentRepository>()
                .As<IStudentRepository<Student>>();


            base.Load(builder);
        }
    }
}
