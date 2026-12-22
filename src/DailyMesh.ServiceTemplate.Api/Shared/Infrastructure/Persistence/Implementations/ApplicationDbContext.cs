// #if(useInbox && useKafka)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;
// #endif
// #if(useOutbox && useKafka)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;
// #endif
using Microsoft.EntityFrameworkCore;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    // #if(useOutbox && useKafka)
    public DbSet<OutboxMessage> OutboxMessages =>
        Set<OutboxMessage>();
    // #endif
    
    // #if(useInbox && useKafka)
    public DbSet<InboxMessage>  InboxMessages =>
        Set<InboxMessage>();
    // #endif
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
        
    }
}