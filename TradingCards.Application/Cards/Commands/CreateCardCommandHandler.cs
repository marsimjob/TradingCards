using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.ValueObjects;

namespace TradingCards.Application.Cards.Commands
{
    public class CreateCardCommandHandler : IRequestHandler<CreateCardCommand, Guid>
    {
        private readonly ICardRepository _repository;
        public CreateCardCommandHandler(ICardRepository repository) 
        { 
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateCardCommand request, CancellationToken cancellationToken)
        {
            var card = new Card(
                Guid.NewGuid(),
                request.Name,
                request.Type,
                request.Category,
                request.Rarity,
                new Money(request.Price, request.Currency),
                request.Description);
            await _repository.AddAsync(card, cancellationToken);
            return card.Id;
        }
    }
}
