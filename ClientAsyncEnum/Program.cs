using GrainInterfaces;
using Microsoft.Extensions.DependencyInjection;
using Shared;

var host = ClientHostBuilder.BuildHost();
await host.StartAsync();
Console.WriteLine("Client successfully connected to silo host");

new Thread(async () =>
           {
               while (true)
                   try
                   {
                       var client = host.Services.GetRequiredService<IClusterClient>();

                       var randomMaxN = Random.Shared.Next(12);
                       var grain      = client.GetGrain<ICalculator>(randomMaxN);
                       RequestContext.Set("aaa", "T" + randomMaxN); // passed to grain

                       await foreach (var s in grain.Powers(randomMaxN))
                           Console.WriteLine(s);
                   }
                   catch (Exception e)
                   {
                       Console.WriteLine($"\n\nException while trying to run client: {e.Message}");
                   }
                   finally
                   {
                       Thread.Sleep(3000);
                   }
           }) {IsBackground = true}.Start();

Console.ReadLine();

await host.StopAsync();
Console.WriteLine("Exited");
Console.ReadLine();