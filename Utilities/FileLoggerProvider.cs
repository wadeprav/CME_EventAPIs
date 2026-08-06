using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace CME.Utilities
{
    public class FileLoggerProvider : ILoggerProvider
    {
        private readonly ConcurrentDictionary<string, FileLogger> _loggers = new ConcurrentDictionary<string, FileLogger>();

        public ILogger CreateLogger(string categoryName)
        {
            return _loggers.GetOrAdd(categoryName, name => new FileLogger(name));
        }

        public void Dispose()
        {
            _loggers.Clear();
        }
    }
}
