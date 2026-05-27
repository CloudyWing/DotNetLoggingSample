namespace CloudyWing.DotNetLogging.Services;

internal sealed class FilteredCategoryService {
    private readonly ILogger<FilteredCategoryService> logger;

    public FilteredCategoryService(ILogger<FilteredCategoryService> logger) {
        this.logger = logger;
    }

    internal void WriteDemoLogs() {
        logger.LogInformation(
            "FilteredCategoryService 的 Information 日誌預期會被 appsettings 過濾。"
        );
        logger.LogWarning("FilteredCategoryService 的 Warning 日誌。");
    }
}

