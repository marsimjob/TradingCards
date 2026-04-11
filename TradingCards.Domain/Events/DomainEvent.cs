using MediatR;

namespace TradingCards.Domain.Events
{
   public abstract record DomainEvent : INotification
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

        protected DomainEvent() { }
    }
}
