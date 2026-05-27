using CloudyWing.DotNetLogging.Models;
using CloudyWing.DotNetLogging.Services;

namespace CloudyWing.DotNetLogging.Endpoints;

internal static class LoggingDemoEndpoints {
    internal static IEndpointRouteBuilder MapLoggingDemoEndpoints(this IEndpointRouteBuilder endpoints) {
        RouteGroupBuilder group = endpoints.MapGroup("/api/logging");

        group.MapGet("", () => Results.Ok(GetEndpointInfos()));
        group.MapPost("categories", (CategoryFilterDemo demo) => Results.Ok(demo.Run()));
        group.MapPost("structured", (StructuredLogDemo demo, string? userId, string? department)
            => TryLogUserLogin(demo.LogLogin, userId, department));
        group.MapPost("is-enabled", async (ExpensiveLogDemo demo, CancellationToken cancellationToken)
            => Results.Ok(await demo.RunAsync(cancellationToken).ConfigureAwait(false)));
        group.MapPost("logger-message-define", (LoggerMessageDefineDemo demo, string? userId, string? department)
            => TryLogUserLogin(demo.LogLogin, userId, department));
        group.MapPost("logger-message-source-generator/by-field", (
            LoggerMessageSourceGeneratorDemo demo,
            string? userId,
            string? department
        ) => TryLogUserLogin(demo.LogLoginByField, userId, department));
        group.MapPost("logger-message-source-generator/by-parameter", (
            LoggerMessageSourceGeneratorDemo demo,
            string? userId,
            string? department
        ) => TryLogUserLogin(demo.LogLoginByParameter, userId, department));
        group.MapPost("logger-message-source-generator/by-extension", (
            LoggerMessageSourceGeneratorDemo demo,
            string? userId,
            string? department
        ) => TryLogUserLogin(demo.LogLoginByExtension, userId, department));

        return endpoints;
    }

    private static IReadOnlyList<EndpointInfo> GetEndpointInfos() {
        return [
            new("POST", "/api/logging/categories", "示範 category 與 appsettings LogLevel 過濾。"),
            new("POST", "/api/logging/structured?userId=U12345&department=研發部", "示範結構化日誌欄位。"),
            new("POST", "/api/logging/is-enabled", "示範 IsEnabled 跳過昂貴操作。"),
            new(
                "POST",
                "/api/logging/logger-message-define?userId=U12345&department=研發部",
                "示範 LoggerMessage.Define 強型別委派。"
            ),
            new(
                "POST",
                "/api/logging/logger-message-source-generator/by-field?userId=U12345&department=研發部",
                "示範 LoggerMessage Source Generator 模式一：類別欄位。"
            ),
            new(
                "POST",
                "/api/logging/logger-message-source-generator/by-parameter?userId=U12345&department=研發部",
                "示範 LoggerMessage Source Generator 模式二：方法參數。"
            ),
            new(
                "POST",
                "/api/logging/logger-message-source-generator/by-extension?userId=U12345&department=研發部",
                "示範 LoggerMessage Source Generator 模式三：擴充方法。"
            )
        ];
    }

    private static IResult TryLogUserLogin(
        Func<string, string, UserLoginLogResult> logAction,
        string? userId,
        string? department
    ) {
        Dictionary<string, string[]> errors = [];

        if (!string.IsNullOrWhiteSpace(userId) && !string.IsNullOrWhiteSpace(department)) {
            return Results.Ok(logAction(userId, department));
        }

        if (string.IsNullOrWhiteSpace(userId)) {
            errors[nameof(userId)] = ["必須提供使用者識別碼。"];
        }

        if (string.IsNullOrWhiteSpace(department)) {
            errors[nameof(department)] = ["必須提供部門名稱。"];
        }

        return Results.ValidationProblem(errors);
    }
}

