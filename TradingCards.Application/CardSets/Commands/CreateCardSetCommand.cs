using MediatR;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.CardSets.Commands
{
    public class CreateCardSetCommand : IRequest<Guid>, IHasName
    {
        public string Name { get; init; } 
        public DateTime ReleaseDate { get; init; }

        public CreateCardSetCommand(string name, DateTime releaseDate)
        {
            Name = name;
            ReleaseDate = releaseDate;
        }
    }
}
