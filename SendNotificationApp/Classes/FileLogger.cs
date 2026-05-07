using SendNotificationApp.Interfaces;

namespace SendNotificationApp.Classes
{
    public class FileLogger : ILogger
    {
        private readonly string _logPath = Resources.logFileName;

        public void Log(string message)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] {message}";
            File.AppendAllText(_logPath, $"{line}\n");
        }

        public void LogError(string message)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] {message}";
            File.AppendAllText(_logPath, $"{line}\n");
        }
    }
}