using TradingCards.Domain.Abstractions;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.Entities.CardSets;
using TradingCards.Domain.Events;
using TradingCards.Domain.ValueObjects;

namespace TradingCards.Domain.Entities.BoosterPacks
{
    public class BoosterPack : AggregateRoot
    {
        public string Name { get; private set; }
        public CardSet CardSet { get; private set; }
        
        public IReadOnlyList<Card> Cards { get; private set; }
        public Money Price { get; private set; }
        public bool IsOpened { get; private set; }

        public BoosterPack(Guid id, string name, CardSet cardSet, List<Card> cards, Money price) : base(id)
        {
            Name = name;
            CardSet = cardSet;
            Cards = cards;
            Price = price;
            IsOpened = false;
        }

        private BoosterPack() { }
        public void Update(string name, Money price)
        {
            Name = name;
            Price = price;
        }
        public void Open()
        {
            if (IsOpened)
                throw new InvalidOperationException("Booster pack is already open.");

            IsOpened = true;
            RaiseDomainEvent(new BoosterPackOpenedEvent(Id));
        }
    }
}
