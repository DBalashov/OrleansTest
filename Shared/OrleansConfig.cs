namespace Shared;

public static class OrleansConfig
{
    public const string ClusterId = "dev";
    public const string ServiceId = "O2";

    public const string RedisHost     = "localhost:6379";
    public const string RedisPassword = "P@ssw0rd";
    public const string RedisUrl      = $"{RedisHost},password={RedisPassword}";
}