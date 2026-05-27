using CloudyWing.DotNetLogging.Models;

namespace CloudyWing.DotNetLogging.Services;

internal sealed class CategoryFilterDemo {
    private readonly FilteredCategoryService filteredCategoryService;
    private readonly VisibleCategoryService visibleCategoryService;

    public CategoryFilterDemo(
        FilteredCategoryService filteredCategoryService,
        VisibleCategoryService visibleCategoryService
    ) {
        this.filteredCategoryService = filteredCategoryService;
        this.visibleCategoryService = visibleCategoryService;
    }

    internal CategoryLogResult Run() {
        filteredCategoryService.WriteDemoLogs();
        visibleCategoryService.WriteDemoLogs();

        return new(
            typeof(FilteredCategoryService).FullName ?? nameof(FilteredCategoryService),
            typeof(VisibleCategoryService).FullName ?? nameof(VisibleCategoryService),
            [
                "FilteredCategoryService 的 Warning 日誌。",
                "VisibleCategoryService 的 Information 日誌。"
            ]
        );
    }
}

