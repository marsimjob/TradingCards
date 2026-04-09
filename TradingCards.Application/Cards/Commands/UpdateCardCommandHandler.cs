using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Domain.Entities.Cards;
using TradingCards.Domain.ValueObjects;

namespace TradingCards.Application.Cards.Commands
{
    public class UpdateCardCommandHandler : IRequestHandler<UpdateCardCommand, Guid>
    {
        private readonly ICardRepository _repository;

        public UpdateCardCommandHandler(ICardRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(UpdateCardCommand request, CancellationToken cancellationToken)
        {
            // Use LINQ to find the card by Id
            Card? card = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (card == null)
            {
                throw new KeyNotFoundException($"Card with Id {request.Id} not found.");
            }

            //Update the card properties
            card.Update(
                name: request.Name,
                type: request.Type,
                category: request.Category,
                rarity: request.Rarity,
                description: request.Description,
                price: new Money(request.Price, request.Currency)
            );

            await _repository.UpdateAsync(card, cancellationToken);

            return card.Id;
        }
    }
}
