using MediatR;
using TradingCards.Application.Abstractions;

namespace TradingCards.Application.Cards.Commands
{
    internal class DeleteCardCommandHandler : IRequestHandler<DeleteCardCommand, Unit>
    {
        private readonly ICardRepository _repository;

        public DeleteCardCommandHandler(ICardRepository repository)
        {
            _repository = repository;
        }
        public async Task<Unit> Handle(DeleteCardCommand request, CancellationToken cancellationToken)
        {
            // Find the card and delete it if id exists
            var card = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (card == null)
            {
                throw new KeyNotFoundException($"Card with Id {request.Id} not found.");
            }

            await _repository.DeleteAsync(card, cancellationToken);

            return Unit.Value;
        }
    }
}
