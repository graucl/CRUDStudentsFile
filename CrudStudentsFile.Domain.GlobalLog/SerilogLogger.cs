using Serilog;
using Serilog.Core;
using Serilog.Sinks.SystemConsole.Themes;

namespace CrudStudentsFile.Domain.GlobalLog
{
    public class SerilogLogger : IVuelingLog
    {
        Logger logger = new LoggerConfiguration().WriteTo.Console(theme: AnsiConsoleTheme.Code)
                                                .WriteTo.File(@"Logs\SerilogLog.txt", rollingInterval: RollingInterval.Day)
                                                .CreateLogger();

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
            logger.Information(message);
        }

        public void Warn(string message)
        {
            logger.Warning(message);
        }
    }
}
