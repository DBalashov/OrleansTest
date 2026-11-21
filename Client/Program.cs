using GrainInterfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Orleans.Configuration;
using Orleans.Runtime;
using Orleans.Runtime.Placement;
using Orleans.Streams;
using Serilog;
using Shared;

var host = buildHost();
await host.StartAsync();
Console.WriteLine("Client successfully connected to silo host");

new Thread(async () =>
           {
               while (true)
                   try
                   {
                       await asyncForeach(host.Services);
                   }
                   catch (Exception e)
                   {
                       Console.WriteLine($"\n\nException while trying to run client: {e.Message}");
                   }
           }) {IsBackground = true}.Start();

// new Thread(async () =>
//            {
//                while (true)
//                    try
//                    {
//                        await asyncStreaming(host.Services);
//                    }
//                    catch (Exception e)
//                    {
//                        Console.WriteLine($"\n\nException while trying to run client: {e.Message}");
//                    }
//            }) {IsBackground = true}.Start();

while (true)
    try
    {
        Console.ReadLine();

        await host.StopAsync();
        Console.WriteLine("Exited");
        Console.ReadLine();
        break;
    }
    catch (Exception e)
    {
        Console.WriteLine($"\n\nException while trying to run client: {e.Message}");
    }

//             var k = i;
//             new Thread(async () =>
//                        {
//                            while (true)
//                            {
//                                //var i1 = int.Parse(Console.ReadLine());
//                                //var x  = await client.GetGrain<IUnitCalculator>(1).Calculate(i1);

//                                // var x = await client.GetGrain<IStateStringAccumulatorGrain>(1).Add(s);
//                                // Console.WriteLine(x);


static IHost buildHost()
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
                                      c.ConfigureServices(s =>
                                                          {
                                                              s.AddPlacementDirector<ShardPlacementStrategy, ShardPlacementDirector>();
                                                              s.AddSingleton<IClientConnectionRetryFilter, ConnectionRetryFilter>();
                                                          });

                                      //c.UseLocalhostClustering();
                                      c.UseRedisClustering(OrleansConfig.RedisUrl);
                                  })
                .Build();

    return client;
}

static async Task asyncForeach(IServiceProvider sp)
{
    var client = sp.GetRequiredService<IClusterClient>();

    //var i1 = int.Parse(Console.ReadLine());
    //var x  = await client.GetGrain<IUnitCalculator>(1).Calculate(i1);
    var k = Random.Shared.Next(24);
    var g = client.GetGrain<ICalculator>(k);
    RequestContext.Set("aaa", "T" + k);

    await foreach (var s in g.Powers(k))
    {
        Console.WriteLine(s);
    }

    Thread.Sleep(3000);
    // var s = Console.ReadLine();
    // if (string.IsNullOrEmpty(s)) break;
    //
    // var x = await client.GetGrain<IStateStringAccumulatorGrain>(1).Add(s);
    // Console.WriteLine(x);
}

static async Task asyncStreaming(IServiceProvider sp)
{
    // var client = sp.GetRequiredService<IClusterClient>();
    //
    // var g         = client.GetGrain<IStreamingGrain>(1);
    // var streamKey = await g.Execute(5);
    // var stream = client
    //             .GetStreamProvider("provider1")
    //             .GetStream<DateTime>(StreamId.Create("RANDOMDATA", streamKey));
    // await stream.SubscribeAsync(OnNextAsync);
    Thread.Sleep(3000);
}

// static async Task OnNextAsync(DateTime item, StreamSequenceToken token)
// {
//     Console.WriteLine("OnNextAsync: item: {0}, token = {1}", item, token);
// }


[GenerateSerializer]
public sealed class ShardPlacementStrategy : PlacementStrategy;

sealed class ShardPlacementDirector : IPlacementDirector
{
    public Task<SiloAddress> OnAddActivation(
        PlacementStrategy strategy, PlacementTarget target, IPlacementContext context)
    {
        var silos = context.GetCompatibleSilos(target).OrderBy(s => s).ToArray();
        var hash  = (uint) target.GrainIdentity.GetUniformHashCode();
        return Task.FromResult(silos[hash % (uint) silos.Length]);
    }
}