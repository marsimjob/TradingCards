using MediatR;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.BoosterPacks.Commands
{
    public class DeleteBoosterPackCommand : IRequest<Unit>, IHasId
    {
        public Guid Id { get; init; }

        public DeleteBoosterPackCommand(Guid id)
        {
            Id = id;
        }
    }
}
