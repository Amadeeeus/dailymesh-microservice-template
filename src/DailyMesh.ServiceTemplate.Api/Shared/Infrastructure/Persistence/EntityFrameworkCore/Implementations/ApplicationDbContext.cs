// #if(useInbox && useKafka)

using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;
// #endif
// #if(useOutbox && useKafka)
// #endif

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    // #if(useOutbox && useKafka && useEfCore)
    public DbSet<OutboxMessage> OutboxMessages =>
        Set<OutboxMessage>();
    // #endif
    
    // #if(useInbox && useKafka && useEfCore)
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