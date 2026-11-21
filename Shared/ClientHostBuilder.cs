using Orleans.Configuration;
using Serilog;

namespace Shared;

public static class ClientHostBuilder
{
    public static IHost BuildHost()
    {
        var client = new HostBuilder()
                    .ConfigureHostConfiguration(r => r.ConfigureAppSettings())
                    .UseSerilog((context, services, config) => config.ReadFrom.Configuration(context.Configuration)
                                                                     .ReadFrom.Services(services)
                                                                     .Enrich.FromLogContext())
                    .UseOrleansClient(c =>
                                      {
                                          c.Configure<ClusterOptions>(o =>
                                                                      {
                                                                          o.ClusterId = OrleansConfig.ClusterId;
                                                                          o.ServiceId = OrleansConfig.ServiceId;
                                                                      });
                                          c.ConfigureServices(s => s.AddSingleton<IClientConnectionRetryFilter, ConnectionRetryFilter>());

                                          // c.UseLocalhostClustering();
                                          c.UseRedisClustering(OrleansConfig.RedisUrl);
                                          // .UseRedisReminderService(o => o.ConfigurationOptions = new()
                                          //                                                        {
                                          //                                                            EndPoints = {"localhost:6379"},
                                          //                                                            Password  = "P@ssw0rd"
                                          //                                                        });;
                                      })
                    .Build();

        return client;
    }
}