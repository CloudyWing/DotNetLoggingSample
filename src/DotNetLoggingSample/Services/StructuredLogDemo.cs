using CloudyWing.DotNetLogging.Models;

namespace CloudyWing.DotNetLogging.Services;

internal sealed class StructuredLogDemo {
    private readonly ILogger<StructuredLogDemo> logger;

    public StructuredLogDemo(ILogger<StructuredLogDemo> logger) {
        this.logger = logger;
    }

    internal UserLoginLogResult LogLogin(string userId, string department) {
        logger.LogInformation(
            "使用者 {UserId} 已登入系統，所屬部門: {Department}",
            userId,
            department
        );

        return new(userId, department, "Structured logging");
    }
}

