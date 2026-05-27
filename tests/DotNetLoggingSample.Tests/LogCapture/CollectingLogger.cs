using Microsoft.Extensions.Logging;

namespace CloudyWing.DotNetLogging.Tests.LogCapture;

internal sealed class CollectingLogger<TCategoryName> : ILogger<TCategoryName> {
    private readonly List<CapturedLogEntry> entries = [];
    private readonly LogLevel minimumLevel;

    public CollectingLogger(LogLevel minimumLevel) {
        this.minimumLevel = minimumLevel;
    }

    internal IReadOnlyList<CapturedLogEntry> Entries => entries;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull {
        return NullScope.Instance;
    }

    public bool IsEnabled(LogLevel logLevel) {
        return logLevel >= minimumLevel;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter
    ) {
        if (!IsEnabled(logLevel)) {
            return;
        }

        entries.Add(new(
            logLevel,
            eventId,
            formatter(state, exception),
            ExtractProperties(state)
        ));
    }

    private static IReadOnlyList<KeyValuePair<string, object?>> ExtractProperties<TState>(TState state) {
        if (state is IEnumerable<KeyValuePair<string, object?>> properties) {
            return properties.ToList();
        }

        return [];
    }

    private sealed class NullScope : IDisposable {
        internal static readonly NullScope Instance = new();

        public void Dispose() {
        }
    }
}

