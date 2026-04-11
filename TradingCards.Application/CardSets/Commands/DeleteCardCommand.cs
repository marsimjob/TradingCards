using MediatR;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.CardSets.Commands
{
    public class DeleteCardSetCommand : IRequest<Unit>, IHasId
    {
            public Guid Id { get; init; }
            public DeleteCardSetCommand(Guid id)
            {
                Id = id;
        }
    }
}
