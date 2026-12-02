namespace MyApp.McpServer.Descriptions
{
    public static class ToolsDescriptions
    {
        public static class DateTimeTools
        {
            public const string GetCurrentDateTime =
                "Get the server's current local date and time in (yyyy-MM-dd HH:mm:ss) format. Use this tool whenever the user asks about " +
                "the current date or time, or when an accurate current date and time is required for " +
                "date/time-related calculations (e.g., calculating the number of days remaining until an event). " +
                "Do not use it for calculations that do not depend on the current date or time.";

            public const string GetCurrentDateTimeWithOffset =
                "Get the server's current local date and time, including its UTC offset. Use this tool only " +
                "when the user explicitly needs the UTC offset or when a calculation requires it. Prefer " +
                "GetCurrentDateTime for general date/time requests.";
        }
    }
}
