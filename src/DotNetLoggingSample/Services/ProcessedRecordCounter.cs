using Microsoft.Extensions.Options;

namespace CloudyWing.DotNetLogging.Services;

internal sealed class ProcessedRecordCounter : IProcessedRecordCounter {
    private readonly IOptions<LoggingDemoOptions> options;

    public ProcessedRecordCounter(IOptions<LoggingDemoOptions> options) {
        this.options = options;
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken) {
        await Task.Delay(TimeSpan.FromMilliseconds(50), cancellationToken).ConfigureAwait(false);

        return options.Value.ProcessedRecordCount;
    }
}

