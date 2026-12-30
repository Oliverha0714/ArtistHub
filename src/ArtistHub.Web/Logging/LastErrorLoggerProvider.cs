namespace ArtistHub.Web.Logging
{
    public class LastErrorLoggerProvider(LastErrorLoggingStore store) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new LastErrorLogger(categoryName, store);
        public void Dispose() { }
    }
}
