using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;

public class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(EntityTypeBuilder<InboxMessage> builder)
    {
        builder.ToTable("InboxMessages");

        builder.HasKey(x => new
        {
            x.MessageId,
            x.ConsumerGroup
        });

        builder.Property(x => x.MessageId)
            .HasColumnName("message_id")
            .IsRequired();
        
        builder.Property(x => x.ConsumerGroup)
            .HasColumnName("consumer_group");
        
        builder.Property(x => x.ProcessedAt)
            .HasColumnName("processed_at")
            .IsRequired();

        builder.HasIndex(x => x.ProcessedAt);
    }
}