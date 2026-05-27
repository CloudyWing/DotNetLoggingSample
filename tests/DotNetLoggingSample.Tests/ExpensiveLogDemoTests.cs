using CloudyWing.DotNetLogging.Models;
using CloudyWing.DotNetLogging.Services;
using CloudyWing.DotNetLogging.Tests.LogCapture;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace CloudyWing.DotNetLogging.Tests;

internal sealed class ExpensiveLogDemoTests {
    [Test]
    public async Task RunAsync_InformationDisabled_DoesNotCallCounterAsync() {
        CollectingLogger<ExpensiveLogDemo> logger = new(LogLevel.Warning);
        IProcessedRecordCounter processedRecordCounter = Substitute.For<IProcessedRecordCounter>();
        ExpensiveLogDemo sut = new(logger, processedRecordCounter);

        ExpensiveLogResult result = await sut.RunAsync(CancellationToken.None);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.WasCounterCalled, Is.False);
            Assert.That(result.ProcessedRecords, Is.Null);
            Assert.That(logger.Entries, Is.Empty);
        }

        _ = processedRecordCounter.DidNotReceive().CountAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task RunAsync_InformationEnabled_CallsCounterAndWritesLogAsync() {
        CollectingLogger<ExpensiveLogDemo> logger = new(LogLevel.Information);
        IProcessedRecordCounter processedRecordCounter = Substitute.For<IProcessedRecordCounter>();
        processedRecordCounter.CountAsync(Arg.Any<CancellationToken>()).Returns(1250);
        ExpensiveLogDemo sut = new(logger, processedRecordCounter);

        ExpensiveLogResult result = await sut.RunAsync(CancellationToken.None);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.WasCounterCalled, Is.True);
            Assert.That(result.ProcessedRecords, Is.EqualTo(1250));
            Assert.That(logger.Entries, Has.Count.EqualTo(1));
            Assert.That(logger.Entries[0].Level, Is.EqualTo(LogLevel.Information));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "Count" && property.Value is 1250
            ));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "{OriginalFormat}"
                    && Equals(property.Value, "系統已完成資料更新，共處理 {Count} 筆資料。")
            ));
        }
    }
}

