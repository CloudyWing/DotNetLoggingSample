namespace CloudyWing.DotNetLogging;

internal sealed class LoggingDemoOptions {
    internal const string SectionName = "LoggingDemo";

    public bool UseJsonConsole { get; set; }

    public int ProcessedRecordCount { get; set; } = 1250;
}

