using TradingCards.Application.Abstractions.Interfaces;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.Enums;

namespace TradingCards.Application.Abstractions;

public interface ICardRepository : IRepository<Card>
{
    Task<IReadOnlyList<Card>> GetByRarityAsync(Rarity rarity, CancellationToken cancellationToken = default);
}