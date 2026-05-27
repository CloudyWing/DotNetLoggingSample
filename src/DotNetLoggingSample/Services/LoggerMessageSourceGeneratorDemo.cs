using CloudyWing.DotNetLogging.Models;

namespace CloudyWing.DotNetLogging.Services;

internal sealed partial class LoggerMessageSourceGeneratorDemo {
    private readonly ILogger<LoggerMessageSourceGeneratorDemo> logger;

    public LoggerMessageSourceGeneratorDemo(ILogger<LoggerMessageSourceGeneratorDemo> logger) {
        this.logger = logger;
    }

    internal UserLoginLogResult LogLoginByField(string userId, string department) {
        LogUserLoggedInByField(userId, department);

        return new(userId, department, "SG - 模式一（類別欄位）");
    }

    internal UserLoginLogResult LogLoginByParameter(string userId, string department) {
        LogUserLoggedInByParameter(logger, userId, department);

        return new(userId, department, "SG - 模式二（方法參數）");
    }

    internal UserLoginLogResult LogLoginByExtension(string userId, string department) {
        logger.LogUserLoggedInByExtension(userId, department);

        return new(userId, department, "SG - 模式三（擴充方法）");
    }

    [LoggerMessage(
        EventId = 3001,
        Level = LogLevel.Information,
        Message = "使用者 {UserId} 已登入系統，所屬部門: {Department}"
    )]
    private partial void LogUserLoggedInByField(string userId, string department);

    [LoggerMessage(
        EventId = 3002,
        Level = LogLevel.Information,
        Message = "使用者 {UserId} 已登入系統，所屬部門: {Department}"
    )]
    private static partial void LogUserLoggedInByParameter(ILogger logger, string userId, string department);
}

internal static partial class LoggerMessageSourceGeneratorExtensions {
    [LoggerMessage(
        EventId = 3003,
        Level = LogLevel.Information,
        Message = "使用者 {UserId} 已登入系統，所屬部門: {Department}"
    )]
    public static partial void LogUserLoggedInByExtension(this ILogger logger, string userId, string department);
}

