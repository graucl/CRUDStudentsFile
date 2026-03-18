using log4net;

namespace CrudStudentsFile.Domain.GlobalLog
{
    public class Log4netLogger : IVuelingLog
    {
        private readonly ILog logger;

        public Log4netLogger()
        {
            logger = LogManager.GetLogger(typeof(Log4netLogger));
        }

        public void Debug(string message)
        {
            logger.Debug(message);
        }

        public void Error(string message)
        {
            logger.Error(message);
        }

        public void Info(string message)
        {
            logger.Info(message);
        }

        public void Warn(string message)
        {
            logger.Warn(message);
        }
    }
}
