using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace TradingEngineServer.Core;

public sealed class TradingEngineServerHostBuilder
{
    public static IHost Build() => Host.CreateDefaultBuilder().ConfigureServices(((context, collection) =>
            {
                collection.AddOptions();
                collection.Configure<TradingEngineServerConfiguration>(context.Configuration.GetSection(nameof(TradingEngineServerConfiguration)));

                collection.AddSingleton<ITradingEngineServer, TradingEngineServer>();

                collection.AddHostedService<TradingEngineServer>();
                
                
            }
        )).Build();
}