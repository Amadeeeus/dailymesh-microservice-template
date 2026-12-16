using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<OutboxMessage> OutboxMessages =>
        Set<OutboxMessage>();
    
    public DbSet<InboxMessage>  InboxMessages =>
        Set<InboxMessage>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
        
    }
}