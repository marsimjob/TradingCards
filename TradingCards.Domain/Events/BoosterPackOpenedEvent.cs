using TradingCards.Domain.Abstractions;

namespace TradingCards.Domain.Events;

public record BoosterPackOpenedEvent : DomainEvent
{
    public Guid BoosterPackId { get; init; }

    public BoosterPackOpenedEvent(Guid boosterPackId)
    {
        BoosterPackId = boosterPackId;
    }
}
