namespace CloudyWing.DotNetLogging.Services;

internal sealed class VisibleCategoryService {
    private readonly ILogger<VisibleCategoryService> logger;

    public VisibleCategoryService(ILogger<VisibleCategoryService> logger) {
        this.logger = logger;
    }

    internal void WriteDemoLogs() {
        logger.LogInformation("VisibleCategoryService 的 Information 日誌。");
    }
}

