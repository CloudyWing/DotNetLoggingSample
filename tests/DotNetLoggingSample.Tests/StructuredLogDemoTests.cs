using CloudyWing.DotNetLogging.Models;
using CloudyWing.DotNetLogging.Services;
using CloudyWing.DotNetLogging.Tests.LogCapture;
using Microsoft.Extensions.Logging;

namespace CloudyWing.DotNetLogging.Tests;

internal sealed class StructuredLogDemoTests {
    [Test]
    public void LogLogin_ValidInput_WritesStructuredProperties() {
        CollectingLogger<StructuredLogDemo> logger = new(LogLevel.Information);
        StructuredLogDemo sut = new(logger);

        UserLoginLogResult result = sut.LogLogin("U12345", "研發部");

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.UserId, Is.EqualTo("U12345"));
            Assert.That(result.Department, Is.EqualTo("研發部"));
            Assert.That(logger.Entries, Has.Count.EqualTo(1));
            Assert.That(logger.Entries[0].Level, Is.EqualTo(LogLevel.Information));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "UserId" && Equals(property.Value, "U12345")
            ));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "Department" && Equals(property.Value, "研發部")
            ));
            Assert.That(logger.Entries[0].Properties, Has.Some.Matches<KeyValuePair<string, object?>>(
                property => property.Key == "{OriginalFormat}"
                    && Equals(property.Value, "使用者 {UserId} 已登入系統，所屬部門: {Department}")
            ));
        }
    }
}

