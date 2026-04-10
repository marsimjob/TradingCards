using MediatR;

namespace TradingCards.Application.CardSets.Commands
{
    public class CreateCardSetCommand : IRequest<Guid>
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
