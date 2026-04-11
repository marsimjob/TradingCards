using TradingCards.Domain.Abstractions;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.Events;

namespace TradingCards.Domain.Entities.CardSets
{
    public class CardSet :  AggregateRoot
    {

        public string Name { get; private set; }
        public DateTime ReleaseDate { get; private set; }
        public IReadOnlyList<Card> Cards { get; private set; }

        public CardSet(Guid id, string name, DateTime releaseDate, List<Card> cards) : base(id)
        {
            Name = name;
            ReleaseDate = releaseDate;
            Cards = cards;
        }
        private CardSet() { } // For EF Core, so it can materialize the entity from the database

        public void Update(string name, DateTime releaseDate)
        {
            Name = name;
            ReleaseDate = releaseDate;

            RaiseDomainEvent(new CardSetUpdatedEvent(Id));
        }
    }
}
