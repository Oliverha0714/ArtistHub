using Mono.TextTemplating;

namespace ArtistHub.Web.Logging
{
    public class LastErrorLogger(string category, LastErrorLoggingStore store) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        //only criticial errors
        public bool IsEnabled(LogLevel logLevel) =>
            logLevel >= LogLevel.Error && logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;
            
            store.LastErrorMessage = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} [{category}]\n" +
                                     $"{formatter(state, exception)}\n{exception}";
            
        }
    }
}
