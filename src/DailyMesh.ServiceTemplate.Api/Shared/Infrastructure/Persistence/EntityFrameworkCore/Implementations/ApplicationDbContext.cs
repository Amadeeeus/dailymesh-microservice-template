//#if (useKafka && useEfCore && useInbox)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;
// #endif
//#if (useKafka && useEfCore && useOutbox)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;
// #endif
using Microsoft.EntityFrameworkCore;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    //#if (useKafka && useEfCore && useOutbox)
    public DbSet<OutboxMessage> OutboxMessages =>
        Set<OutboxMessage>();
    // #endif
    
    //#if (useKafka && useEfCore && useInbox)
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