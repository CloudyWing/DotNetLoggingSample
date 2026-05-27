namespace CloudyWing.DotNetLogging.Models;

internal sealed record UserLoginLogResult(
    string UserId,
    string Department,
    string Strategy
);

