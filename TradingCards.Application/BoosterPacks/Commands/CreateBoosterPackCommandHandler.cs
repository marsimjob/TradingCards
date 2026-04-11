using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Domain.Entities.BoosterPacks;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.ValueObjects;

namespace TradingCards.Application.BoosterPacks.Commands
{
    public class CreateBoosterPackCommandHandler : IRequestHandler<CreateBoosterPackCommand, Guid>
    {
        private readonly IBoosterPackRepository _boosterPackRepository;
        private readonly ICardSetRepository _cardSetRepository;

        public CreateBoosterPackCommandHandler(IBoosterPackRepository boosterPackRepository, ICardSetRepository cardSetRepository)
        {
            _boosterPackRepository = boosterPackRepository;
            _cardSetRepository = cardSetRepository;
        }
        public async Task<Guid> Handle(CreateBoosterPackCommand request, CancellationToken cancellationToken)
        {
            var cardSet = await _cardSetRepository.GetByIdAsync(request.CardSetId, cancellationToken);
            if (cardSet == null)
                throw new KeyNotFoundException($"CardSet with ID {request.CardSetId} not found.");

            var boosterPack = new BoosterPack(
                              Guid.NewGuid(),
                              request.Name,
                              cardSet,
                              new List<Card>(),
                              new Money(request.Price, request.Currency));

            await _boosterPackRepository.AddAsync(boosterPack, cancellationToken);

            return boosterPack.Id;

        }
    }
}
