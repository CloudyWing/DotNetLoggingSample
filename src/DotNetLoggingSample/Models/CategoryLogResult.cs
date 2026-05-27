namespace CloudyWing.DotNetLogging.Models;

internal sealed record CategoryLogResult(
    string FilteredCategory,
    string VisibleCategory,
    IReadOnlyList<string> ExpectedVisibleMessages
);

