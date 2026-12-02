using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;
using MyApp.McpServer.Descriptions;
using System.ComponentModel;

namespace MyApp.McpServer.Tools
{
    [Authorize]
    [McpServerToolType]
    public class DateTimeTools : Tool
    {
        public DateTimeTools(ILoggerFactory loggerFactory, IHttpClientFactory httpClientFactory)
            : base(loggerFactory, httpClientFactory)
        {
        }

        [McpServerTool(ReadOnly = true)]
        [McpMeta("category", "general")]
        [Description(ToolsDescriptions.DateTimeTools.GetCurrentDateTime)]
        public string GetCurrentDateTime()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [McpServerTool(ReadOnly = true)]
        [McpMeta("category", "general")]
        [Description(ToolsDescriptions.DateTimeTools.GetCurrentDateTimeWithOffset)]
        public string GetCurrentDateTimeWithOffset()
        {
            return DateTimeOffset.Now.ToString("O");
        }
    }
}
