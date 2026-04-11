using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Application.BoosterPacks.DTOs;

namespace TradingCards.Application.BoosterPacks.Queries
{
    public class GetBoosterPackByIdQueryHandler : IRequestHandler<GetBoosterPackByIdQuery, BoosterPackDto>
    {
        private readonly IBoosterPackRepository _repository;

        public GetBoosterPackByIdQueryHandler(IBoosterPackRepository repository)
        {
            _repository = repository;
        }

        public async Task<BoosterPackDto> Handle(GetBoosterPackByIdQuery request, CancellationToken cancellationToken)
        {
            var boosterPack = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (boosterPack == null)
            {
                throw new KeyNotFoundException($"BoosterPack with ID {request.Id} not found.");
            }

            return new BoosterPackDto(
                boosterPack.Id,
                boosterPack.Name,
                boosterPack.CardSet.Name,
                boosterPack.Cards.Count,
                boosterPack.Price.Amount,
                boosterPack.Price.Currency,
                boosterPack.IsOpened);
        }
    }
}
