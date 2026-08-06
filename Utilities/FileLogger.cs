using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text;

namespace CME.Utilities
{
    public class FileLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly string _logsDirectory;
        private static readonly object _fileLock = new object();

        public FileLogger(string categoryName)
        {
            _categoryName = categoryName;
            _logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            
            if (!Directory.Exists(_logsDirectory))
            {
                Directory.CreateDirectory(_logsDirectory);
            }
        }

        public IDisposable BeginScope<TState>(TState state) => null!;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception exception,
            Func<TState, Exception, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;
            if (formatter == null) return;

            var message = formatter(state, exception);
            if (string.IsNullOrEmpty(message) && exception == null) return;

            var todayDate = DateTime.Now.ToString("yyyy-MM-dd");
            var fileName = $"app_{todayDate}.txt";
            var filePath = Path.Combine(_logsDirectory, fileName);

            var sb = new StringBuilder();
            sb.AppendLine("--------------------------------------------------------------------------------");
            sb.AppendLine($"[TIMESTAMP] : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff zzz}");
            sb.AppendLine($"[LEVEL]     : {logLevel.ToString().ToUpper()}");
            sb.AppendLine($"[CATEGORY]  : {_categoryName}");
            if (eventId.Id != 0 || !string.IsNullOrEmpty(eventId.Name))
            {
                sb.AppendLine($"[EVENT ID]  : {eventId.Id} ({eventId.Name})");
            }
            sb.AppendLine($"[MESSAGE]   : {message}");

            if (exception != null)
            {
                sb.AppendLine($"[EXCEPTION] : {exception.GetType().FullName}");
                sb.AppendLine($"[EX MESSAGE]: {exception.Message}");
                if (exception.InnerException != null)
                {
                    sb.AppendLine($"[INNER EX]  : {exception.InnerException.GetType().FullName} - {exception.InnerException.Message}");
                }
                sb.AppendLine($"[STACKTRACE]:");
                sb.AppendLine(exception.StackTrace);
            }
            sb.AppendLine("--------------------------------------------------------------------------------");

            lock (_fileLock)
            {
                try
                {
                    File.AppendAllText(filePath, sb.ToString(), Encoding.UTF8);
                }
                catch
                {
                    // Fallback to suppress file access exceptions
                }
            }
        }
    }

    public static class AppFileLogger
    {
        private static readonly string _logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        private static readonly object _lock = new object();

        public static void LogDetail(string logType, string title, string details, Exception ex = null)
        {
            try
            {
                if (!Directory.Exists(_logsDirectory))
                {
                    Directory.CreateDirectory(_logsDirectory);
                }

                var todayDate = DateTime.Now.ToString("yyyy-MM-dd");
                var fileName = $"application_detailed_{todayDate}.txt";
                var filePath = Path.Combine(_logsDirectory, fileName);

                var sb = new StringBuilder();
                sb.AppendLine("================================================================================");
                sb.AppendLine($"[TIMESTAMP]  : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff zzz}");
                sb.AppendLine($"[LOG TYPE]   : {logType.ToUpper()}");
                sb.AppendLine($"[TITLE]      : {title}");
                sb.AppendLine("--------------------------------------------------------------------------------");
                sb.AppendLine(details);

                if (ex != null)
                {
                    sb.AppendLine("--------------------------------------------------------------------------------");
                    sb.AppendLine($"[EXCEPTION DETAILS]");
                    sb.AppendLine($"Type      : {ex.GetType().FullName}");
                    sb.AppendLine($"Message   : {ex.Message}");
                    sb.AppendLine($"TargetSite: {ex.TargetSite}");
                    sb.AppendLine($"Source    : {ex.Source}");
                    if (ex.InnerException != null)
                    {
                        sb.AppendLine($"InnerEx   : {ex.InnerException.GetType().FullName} - {ex.InnerException.Message}");
                    }
                    sb.AppendLine($"StackTrace:");
                    sb.AppendLine(ex.StackTrace);
                }
                sb.AppendLine("================================================================================");
                sb.AppendLine();

                lock (_lock)
                {
                    File.AppendAllText(filePath, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // Fallback
            }
        }
    }
}
