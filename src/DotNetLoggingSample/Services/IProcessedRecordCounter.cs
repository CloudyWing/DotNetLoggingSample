namespace CloudyWing.DotNetLogging.Services;

internal interface IProcessedRecordCounter {
    Task<int> CountAsync(CancellationToken cancellationToken);
}

