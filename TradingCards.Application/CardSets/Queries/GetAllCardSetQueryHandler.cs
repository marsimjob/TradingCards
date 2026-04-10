using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Application.CardSets.DTOs;

namespace TradingCards.Application.CardSets.Queries
{
    public class GetAllCardSetQueryHandler : IRequestHandler<GetAllCardSetQuery, IReadOnlyList<CardSetDto>>
    {
        private readonly ICardSetRepository _repository;
        public GetAllCardSetQueryHandler(ICardSetRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<CardSetDto>> Handle(GetAllCardSetQuery request, CancellationToken cancellationToken)
        {
            var cardSet = await _repository.GetAllAsync(cancellationToken);
            IReadOnlyList<CardSetDto> returnList =  cardSet.Select(cardSet => new CardSetDto
                                                    (
                                                     cardSet.Id,
                                                     cardSet.Name,
                                                     cardSet.ReleaseDate,
                                                     cardSet.Cards.Count))
                                                     .ToList();

            return returnList;
        }
    }
}
