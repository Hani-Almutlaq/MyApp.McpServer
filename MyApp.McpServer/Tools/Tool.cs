namespace MyApp.McpServer.Tools
{
    public abstract class Tool
    {
        protected ILogger Logger { get; }

        protected HttpClient HttpClient { get; }

        protected Tool(ILoggerFactory loggerFactory, IHttpClientFactory httpClientFactory)
        {
            Logger = loggerFactory.CreateLogger(GetType());
            HttpClient = httpClientFactory.CreateClient("tool");
        }
    }
}
