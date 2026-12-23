namespace Reflag.NetStandardConsumer;

public static class NetStandardConsumer
{
    public static ReflagClientOptions CreateOfflineOptions(IReadOnlyDictionary<string, bool> flagOverrides)
    {
        return new ReflagClientOptions { Offline = true, FlagOverrides = flagOverrides };
    }

    public static ReflagContext CreateContext(string companyId, string userId)
    {
        return new ReflagContext
        {
            Company = new ReflagCompanyContext { Id = companyId },
            User = new ReflagUserContext { Id = userId },
        };
    }

    public static ReflagTelemetryOptions CreateTelemetryOptions(bool enableTelemetry)
    {
        return new ReflagTelemetryOptions { EnableTelemetry = enableTelemetry };
    }
}
