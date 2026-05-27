using CloudyWing.DotNetLogging.Services;
using CloudyWing.DotNetLogging.Tests.LogCapture;
using Microsoft.Extensions.Logging;

namespace CloudyWing.DotNetLogging.Tests;

internal sealed class LoggerMessageDefineDemoTests {
    [Test]
    public void LogLogin_ValidInput_WritesExpectedEventAndProperties() {
        CollectingLogger<LoggerMessageDefineDemo> logger = new(LogLevel.Information);
        LoggerMessageDefineDemo sut = new(logger);

        sut.LogLogin("U12345", "研發部");

        using (Assert.EnterMultipleScope()) {
            Assert.That(logger.Entries, Has.Count.EqualTo(1));
            Assert.That(logger.Entries[0].EventId.Id, Is.EqualTo(1001));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "UserId" && Equals(property.Value, "U12345")
            ));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "Department" && Equals(property.Value, "研發部")
            ));
        }
    }
}

