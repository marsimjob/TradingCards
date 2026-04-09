using TradingCards.Domain.Events;

namespace TradingCards.Domain.Abstractions
{
    public abstract class AggregateRoot : Entity
    {
        private readonly List<DomainEvent> _domainEvents = new List<DomainEvent>();
        protected AggregateRoot(Guid id) : base(id) { }
        protected AggregateRoot() { } // EF Core requires a parameterless constructor for materialization
        public IReadOnlyList<DomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();
        protected void RaiseDomainEvent(DomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    }
}
