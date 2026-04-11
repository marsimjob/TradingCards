using MediatR;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.BoosterPacks.Commands
{
    public class OpenBoosterPackCommand : IRequest<Guid>, IHasId
    {
        public Guid Id { get; init; }

        public OpenBoosterPackCommand(Guid id)
        {
            Id = id;
        }
    }
}
