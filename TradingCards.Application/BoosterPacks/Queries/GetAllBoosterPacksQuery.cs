using MediatR;
using TradingCards.Application.BoosterPacks.DTOs;

namespace TradingCards.Application.BoosterPacks.Queries
{
    public class GetAllBoosterPacksQuery : IRequest<IReadOnlyList<BoosterPackDto>>
    {
    }
}
