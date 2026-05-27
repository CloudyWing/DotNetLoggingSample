namespace CloudyWing.DotNetLogging.Models;

internal sealed record EndpointInfo(
    string Method,
    string Path,
    string Description
);

