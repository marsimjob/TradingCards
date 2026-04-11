namespace TradingCards.Domain.Events
{
    public record CardSetUpdatedEvent : DomainEvent
    {
        public Guid CardSetId { get ; set; }
        public CardSetUpdatedEvent(Guid id)
        {
            Id = id;
        }
    }
}