using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderPlatform.Persistence.Outbox; 

namespace OrderPlatform.Persistence
{
    public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
    {
        public void Configure(EntityTypeBuilder<OutboxMessage> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Type)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(o => o.Payload)
                .IsRequired();

            builder.Property(o => o.OccurredOn)
                .IsRequired();

            builder.HasIndex(o => o.ProcessedOn);
        }
    }
}