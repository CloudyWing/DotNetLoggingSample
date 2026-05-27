using Microsoft.Extensions.Logging;

namespace CloudyWing.DotNetLogging.Tests.LogCapture;

internal sealed record CapturedLogEntry(
    LogLevel Level,
    EventId EventId,
    string Message,
    IReadOnlyList<KeyValuePair<string, object?>> Properties
);

