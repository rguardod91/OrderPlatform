using Microsoft.EntityFrameworkCore;
using OrderPlatform.Persistence;
using OrderPlatform.Persistence.Outbox;
using OrderPlatform.BackgroundWorkers.BackgroundWorkers.Services;

namespace OrderPlatform.BackgroundWorkers.BackgroundWorkers
{
    public class OutboxProcessorWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly RabbitMqPublisher _publisher;
        private readonly ILogger<OutboxProcessorWorker> _logger;

        public OutboxProcessorWorker(
            IServiceScopeFactory scopeFactory,
            RabbitMqPublisher publisher,
            ILogger<OutboxProcessorWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _publisher = publisher;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var messages = await dbContext.OutboxMessages
                        .Where(m => m.ProcessedOn == null)
                        .OrderBy(m => m.OccurredOn)
                        .Take(20)
                        .ToListAsync(stoppingToken);

                    foreach (var message in messages)
                    {
                        try
                        {
                            _publisher.Publish(message.Type, message.Payload);

                            message.MarkAsProcessed();
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error publishing message {MessageId}", message.Id);
                        }
                    }

                    await dbContext.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, "Outbox processing failed.");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}