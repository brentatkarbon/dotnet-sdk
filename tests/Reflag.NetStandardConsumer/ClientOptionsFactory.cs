namespace Reflag.NetStandardConsumer;

public static class ClientOptionsFactory
{
    public static ReflagClientOptions Create(string secretKey)
    {
        return new ReflagClientOptions { SecretKey = secretKey };
    }
}
