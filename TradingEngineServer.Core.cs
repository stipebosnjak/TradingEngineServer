using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TradingEngineServer.Core;

public sealed class TradingEngineServer : BackgroundService, ITradingEngineServer
{
    private readonly ILogger<TradingEngineServer> _logger;
    private readonly IOptions<TradingEngineServerConfiguration> _options;
    private readonly TradingEngineServerConfiguration _configuration;

    public TradingEngineServer(ILogger<TradingEngineServer> logger, IOptions<TradingEngineServerConfiguration> options)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configuration = options.Value ?? throw new ArgumentNullException(nameof(options)); 
    }
    
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            
        }
        
        return Task.CompletedTask;
    }

    public Task Run(CancellationToken token) => ExecuteAsync(token);
}