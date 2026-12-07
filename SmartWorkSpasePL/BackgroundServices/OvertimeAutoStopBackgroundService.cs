
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SmartWorkSpasePLL.Services.Interfaces;

namespace SmartWorkSpasePL.BackgroundServices
{
    public class OvertimeAutoStopBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OvertimeAutoStopBackgroundService> _logger;

        public OvertimeAutoStopBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<OvertimeAutoStopBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var overtimeService = scope.ServiceProvider
                        .GetRequiredService<IOvertimeSessionService>();

                    await overtimeService.StopExpiredOvertimeSessionsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "An error occurred while automatically stopping overtime sessions.");
                }

                try
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(15),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
