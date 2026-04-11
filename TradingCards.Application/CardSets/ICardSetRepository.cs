using TradingCards.Application.Abstractions.Interfaces;
using TradingCards.Domain.Entities.CardSets;

namespace TradingCards.Application.Abstractions;

public interface ICardSetRepository : IRepository<CardSet>
{
}