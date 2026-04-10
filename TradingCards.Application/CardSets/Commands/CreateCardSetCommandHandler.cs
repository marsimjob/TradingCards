using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.Entities.CardSets;

namespace TradingCards.Application.CardSets.Commands
{
    public class CreateCardSetCommandHandler : IRequestHandler<CreateCardSetCommand, Guid>
    {
        private readonly ICardSetRepository _cardSetRepository;
        public CreateCardSetCommandHandler(ICardSetRepository cardSetRepository) 
        { 
            _cardSetRepository = cardSetRepository;
        }
        public async Task<Guid> Handle(CreateCardSetCommand request, CancellationToken cancellationToken)
        {
            var cardSet = new CardSet(Guid.NewGuid(), request.Name, request.ReleaseDate, new List<Card>());
            await _cardSetRepository.AddAsync(cardSet, cancellationToken);

            return cardSet.Id;
        }
    }
}
