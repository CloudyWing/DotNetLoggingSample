using CloudyWing.DotNetLogging.Models;

namespace CloudyWing.DotNetLogging.Services;

internal sealed class LoggerMessageDefineDemo {
    private static readonly Action<ILogger, string, string, Exception?> LogUserLoggedIn =
        LoggerMessage.Define<string, string>(
            LogLevel.Information,
            new EventId(1001, nameof(LogUserLoggedIn)),
            "使用者 {UserId} 已登入系統，所屬部門: {Department}"
        );

    private readonly ILogger<LoggerMessageDefineDemo> logger;

    public LoggerMessageDefineDemo(ILogger<LoggerMessageDefineDemo> logger) {
        this.logger = logger;
    }

    internal UserLoginLogResult LogLogin(string userId, string department) {
        LogUserLoggedIn(logger, userId, department, null);

        return new(userId, department, "LoggerMessage.Define");
    }
}

