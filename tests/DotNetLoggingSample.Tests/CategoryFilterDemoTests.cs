using CloudyWing.DotNetLogging.Services;
using CloudyWing.DotNetLogging.Tests.LogCapture;
using Microsoft.Extensions.Logging;

namespace CloudyWing.DotNetLogging.Tests;

internal sealed class CategoryFilterDemoTests {
    [Test]
    public void Run_CategorySpecificMinimumLevel_FiltersExpectedMessages() {
        CollectingLogger<FilteredCategoryService> filteredLogger = new(LogLevel.Warning);
        CollectingLogger<VisibleCategoryService> visibleLogger = new(LogLevel.Information);
        FilteredCategoryService filteredCategoryService = new(filteredLogger);
        VisibleCategoryService visibleCategoryService = new(visibleLogger);
        CategoryFilterDemo sut = new(filteredCategoryService, visibleCategoryService);

        sut.Run();

        using (Assert.EnterMultipleScope()) {
            Assert.That(filteredLogger.Entries, Has.Count.EqualTo(1));
            Assert.That(filteredLogger.Entries[0].Level, Is.EqualTo(LogLevel.Warning));
            Assert.That(filteredLogger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "{OriginalFormat}"
                    && Equals(property.Value, "FilteredCategoryService 的 Warning 日誌。")
            ));
            Assert.That(visibleLogger.Entries, Has.Count.EqualTo(1));
            Assert.That(visibleLogger.Entries[0].Level, Is.EqualTo(LogLevel.Information));
            Assert.That(visibleLogger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "{OriginalFormat}"
                    && Equals(property.Value, "VisibleCategoryService 的 Information 日誌。")
            ));
        }
    }
}

