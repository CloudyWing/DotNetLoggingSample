namespace CloudyWing.DotNetLogging.Models;

internal sealed record ExpensiveLogResult(
    bool WasCounterCalled,
    int? ProcessedRecords
);

