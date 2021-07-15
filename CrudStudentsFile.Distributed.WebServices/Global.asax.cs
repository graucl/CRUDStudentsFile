using Autofac;
using Autofac.Integration.Wcf;
using CrudStudentsFile.Distributed.WebServices.Configuration;
using System;

namespace CrudStudentsFile.Distributed.WebServices
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            log4net.Config.XmlConfigurator.Configure();
            IContainer container = AutofacConfiguration.Configure();
            AutofacHostFactory.Container = container;
        }
    }
}