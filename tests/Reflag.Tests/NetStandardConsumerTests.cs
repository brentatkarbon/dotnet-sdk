using Reflag.NetStandardConsumer;
using Xunit;

namespace Reflag.Tests;

public sealed class NetStandardConsumerTests
{
    [Fact]
    public void A_netstandard_library_can_set_init_only_properties()
    {
        var options = ClientOptionsFactory.Create("example-secret-key");

        Assert.Equal("example-secret-key", options.SecretKey);
    }
}
