using MediatR;
using TradingCards.Application.BoosterPacks.DTOs;

namespace TradingCards.Application.BoosterPacks.Queries
{
    public class GetBoosterPackByIdQuery : IRequest<BoosterPackDto>
    {
        public Guid Id { get; init; }

        public GetBoosterPackByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
