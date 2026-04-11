using MediatR;
using TradingCards.Application.Abstractions;

namespace TradingCards.Application.CardSets.Commands
{

    public class DeleteCardCommandHandler : IRequestHandler<DeleteCardSetCommand, Unit>
    {
        private readonly ICardSetRepository _cardSetRepository;

        public DeleteCardCommandHandler(ICardSetRepository cardSetRepository)
        {
            _cardSetRepository = cardSetRepository;
        }
        public async Task<Unit> Handle(DeleteCardSetCommand request, CancellationToken cancellationToken)
        {
            // Look for the card set that contains the card with the specified ID
            var cardSet = await _cardSetRepository.GetByIdAsync(request.Id, cancellationToken);
            if(cardSet == null)
            {
                // If the card set is not found, throw a <<KEY>>NotFoundException
                throw new KeyNotFoundException($"Card set with ID {request.Id} not found.");
            }
            else
                // Delete and update with DeleteAsync
                await _cardSetRepository.DeleteAsync(cardSet, cancellationToken);

            return Unit.Value;
        }
    }
}
