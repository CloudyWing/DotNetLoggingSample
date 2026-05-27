using CloudyWing.DotNetLogging.Models;

namespace CloudyWing.DotNetLogging.Services;

internal sealed class ExpensiveLogDemo {
    private readonly ILogger<ExpensiveLogDemo> logger;
    private readonly IProcessedRecordCounter processedRecordCounter;

    public ExpensiveLogDemo(
        ILogger<ExpensiveLogDemo> logger,
        IProcessedRecordCounter processedRecordCounter
    ) {
        this.logger = logger;
        this.processedRecordCounter = processedRecordCounter;
    }

    internal async Task<ExpensiveLogResult> RunAsync(CancellationToken cancellationToken) {
        if (!logger.IsEnabled(LogLevel.Information)) {
            return new(false, null);
        }

        int processedRecords = await processedRecordCounter
            .CountAsync(cancellationToken)
            .ConfigureAwait(false);

        logger.LogInformation(
            "系統已完成資料更新，共處理 {Count} 筆資料。",
            processedRecords
        );

        return new(true, processedRecords);
    }
}

