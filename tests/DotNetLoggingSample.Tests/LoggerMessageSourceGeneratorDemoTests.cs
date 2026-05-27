using CloudyWing.DotNetLogging.Services;
using CloudyWing.DotNetLogging.Tests.LogCapture;
using Microsoft.Extensions.Logging;

namespace CloudyWing.DotNetLogging.Tests;

internal sealed class LoggerMessageSourceGeneratorDemoTests {
    [Test]
    public void LogLoginByField_InformationDisabled_DoesNotWriteLog() {
        CollectingLogger<LoggerMessageSourceGeneratorDemo> logger = new(LogLevel.Warning);
        LoggerMessageSourceGeneratorDemo sut = new(logger);

        sut.LogLoginByField("U12345", "研發部");

        Assert.That(logger.Entries, Is.Empty);
    }

    [Test]
    public void LogLoginByField_ValidInput_WritesExpectedEventAndProperties() {
        CollectingLogger<LoggerMessageSourceGeneratorDemo> logger = new(LogLevel.Information);
        LoggerMessageSourceGeneratorDemo sut = new(logger);

        sut.LogLoginByField("U12345", "研發部");

        AssertUserLoginEntry(logger, 3001);
    }

    [Test]
    public void LogLoginByParameter_ValidInput_WritesExpectedEventAndProperties() {
        CollectingLogger<LoggerMessageSourceGeneratorDemo> logger = new(LogLevel.Information);
        LoggerMessageSourceGeneratorDemo sut = new(logger);

        sut.LogLoginByParameter("U12345", "研發部");

        AssertUserLoginEntry(logger, 3002);
    }

    [Test]
    public void LogLoginByExtension_ValidInput_WritesExpectedEventAndProperties() {
        CollectingLogger<LoggerMessageSourceGeneratorDemo> logger = new(LogLevel.Information);
        LoggerMessageSourceGeneratorDemo sut = new(logger);

        sut.LogLoginByExtension("U12345", "研發部");

        AssertUserLoginEntry(logger, 3003);
    }

    private static void AssertUserLoginEntry(
        CollectingLogger<LoggerMessageSourceGeneratorDemo> logger,
        int expectedEventId
    ) {
        using (Assert.EnterMultipleScope()) {
            Assert.That(logger.Entries, Has.Count.EqualTo(1));
            Assert.That(logger.Entries[0].EventId.Id, Is.EqualTo(expectedEventId));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "UserId" && Equals(property.Value, "U12345")
            ));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "Department" && Equals(property.Value, "研發部")
            ));
        }
    }
}
