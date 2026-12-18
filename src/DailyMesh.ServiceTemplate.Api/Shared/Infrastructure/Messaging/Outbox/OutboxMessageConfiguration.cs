using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");

        builder.HasKey(x => x.MessageId);
        
        builder.Property(x => x.Topic)
            .IsRequired();
        
        builder.Property(x=>x.Key)
            .IsRequired();
    }
}