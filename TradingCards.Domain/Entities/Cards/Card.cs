using TradingCards.Domain.Abstractions;
using TradingCards.Domain.Enums;
using TradingCards.Domain.Events;
using TradingCards.Domain.ValueObjects;

namespace TradingCards.Domain.Entities.Cards;

public class Card : AggregateRoot
{
    public string Name { get; private set; }
    public CardType Type { get; private set; }
    public CardCategory Category { get; private set; }
    public Rarity Rarity { get; private set; }
    public Money Price { get; private set; }
    public string Description { get; private set; }

    public Card(
        Guid id,
        string name,
        CardType type,
        CardCategory category,
        Rarity rarity,
        Money price,
        string description) : base(id)
    {
        Name = name;
        Type = type;
        Category = category;
        Rarity = rarity;
        Price = price;
        Description = description;
    }
    
    public void Update(
        string name,
        CardType type,
        CardCategory category,
        Rarity rarity,
        string description,
        Money price)
    {
        Name = name;
        Type = type;
        Category = category;
        Rarity = rarity;
        Description = description;
        Price = price;

        RaiseDomainEvent(new CardUpdatedEvent(Id));

    }

    private Card() { } // EF Core
}