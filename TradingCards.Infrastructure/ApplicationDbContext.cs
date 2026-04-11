using MediatR;
using Microsoft.EntityFrameworkCore;
using TradingCards.Domain.Abstractions;
using TradingCards.Domain.Entities.BoosterPacks;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.Entities.CardSets;

namespace TradingCards.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IPublisher _publisher; //from MediatR's IPublisher
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IPublisher publisher)
                : base(options)
        {
            _publisher = publisher;
        }
        public DbSet<Card> Cards { get; set; }
        public DbSet<CardSet> CardSets { get; set; }
        public DbSet<BoosterPack> BoosterPacks { get; set; }


        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Find all Aggragate Roots with MediatR's ChangeTracker and LINQ (get all the aggragate roots with Domain Events)
            var aggregateRoots = ChangeTracker.Entries<AggregateRoot>()
                                              .Select(entry => entry.Entity)
                                              .Where(entity => entity.GetDomainEvents().Any())
                                              .ToList();
            // Get the Domain Events by listing them from the selected Domain-Event-Holding Aggregates
            var domainEvents = aggregateRoots
                              .SelectMany(entity => entity.GetDomainEvents())
                              .ToList();

            // Save changes to the database
            var result = await base.SaveChangesAsync(cancellationToken);
            
            // Dispatch each domain event via MediatR
            foreach (var domainEvent in domainEvents)
            {
                await _publisher.Publish(domainEvent, cancellationToken);
            }
            
            // Clear the events from the aggregates
            foreach (var aggregateRoot in aggregateRoots)
            {
                aggregateRoot.ClearDomainEvents();
            }
            return result;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
