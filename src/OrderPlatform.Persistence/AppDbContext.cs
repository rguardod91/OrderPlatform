using Microsoft.EntityFrameworkCore;
using OrderPlatform.Domain.Orders;
using OrderPlatform.Persistence.Outbox;
using System.Text.Json;
namespace OrderPlatform.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var domainEvents = ChangeTracker
                .Entries<Order>()
                .Select(e => e.Entity)
                .SelectMany(e => e.DomainEvents)
                .ToList();

            foreach (var domainEvent in domainEvents)
            {
                var outboxMessage = new OutboxMessage(
                    Guid.NewGuid(),
                    domainEvent.OccurredOn,
                    domainEvent.GetType().Name,
                    JsonSerializer.Serialize(domainEvent)
                );

                OutboxMessages.Add(outboxMessage);
            }

            var result = await base.SaveChangesAsync(cancellationToken);

            foreach (var entry in ChangeTracker.Entries<Order>())
            {
                entry.Entity.ClearDomainEvents();
            }

            return result;
        }
    }
}