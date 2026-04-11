using MediatR;
using TradingCards.Application.Abstractions.Interfaces;
using TradingCards.Domain.Entities.Cards;
namespace TradingCards.Application.BoosterPacks.Commands
{
    public class CreateBoosterPackCommand : IRequest<Guid>, IHasName
    {
        public string Name {  get; init; }
        public Guid CardSetId { get; init; }

        public IReadOnlyList<Card> Cards { get; init; }
        public decimal Price { get; init; }
        public string Currency { get; init; }

        public CreateBoosterPackCommand( string name, Guid cardSetId,
                                        List<Card> cards, decimal price, string currency)
        {
            Name = name;
            CardSetId = cardSetId;
            Cards = cards;
            Price = price;
            Currency = currency;
        }
    }
}
