using Xunit;

namespace Reflag.Tests;

public sealed class NetStandardConsumerTests
{
    [Fact]
    public async Task A_netstandard_library_can_set_init_only_properties_on_any_runtime()
    {
        var options = NetStandardConsumer.NetStandardConsumer.CreateOfflineOptions(
            new Dictionary<string, bool> { ["enabled"] = true });
        var context = NetStandardConsumer.NetStandardConsumer.CreateContext("company-1", "user-1");
        var telemetry = NetStandardConsumer.NetStandardConsumer.CreateTelemetryOptions(enableTelemetry: false);

        await using var client = new ReflagClient(options);
        await client.InitializeAsync();

        Assert.True(client.GetFlag("enabled", context, telemetry));
        Assert.Equal("company-1", context.Company?.Id);
        Assert.Equal("user-1", context.User?.Id);
        Assert.False(telemetry.EnableTelemetry);
    }
}
