using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Application.BoosterPacks.DTOs;

namespace TradingCards.Application.BoosterPacks.Queries
{
    public class GetAllBoosterPacksQueryHandler : IRequestHandler<GetAllBoosterPacksQuery, IReadOnlyList<BoosterPackDto>>
    {
        private readonly IBoosterPackRepository _repository;

        public GetAllBoosterPacksQueryHandler(IBoosterPackRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<BoosterPackDto>> Handle(GetAllBoosterPacksQuery request, CancellationToken cancellationToken)
        {
            var boosterPacks = await _repository.GetAllAsync(cancellationToken);
            return boosterPacks.Select(bp => new BoosterPackDto(
                bp.Id,
                bp.Name,
                bp.CardSet.Name,
                bp.Cards.Count,
                bp.Price.Amount,
                bp.Price.Currency,
                bp.IsOpened))
                .ToList();
        }
    }
}
