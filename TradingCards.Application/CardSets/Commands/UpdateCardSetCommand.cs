using MediatR;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.CardSets.Commands
{
    public class UpdateCardSetCommand : IRequest<Guid>, IHasId, IHasName
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime ReleaseDate { get; set; }

        public UpdateCardSetCommand(Guid id, string name, string description, DateTime releaseDate)
        {
            Id = id;
            Name = name;
            Description = description;
            ReleaseDate = releaseDate;
        }
    }
}
