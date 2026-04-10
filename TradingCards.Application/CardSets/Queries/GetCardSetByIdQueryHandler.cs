using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Abstractions;
using TradingCards.Application.CardSets.DTOs;

namespace TradingCards.Application.CardSets.Queries
{
    public class GetCardSetByIdQueryHandler : IRequestHandler<GetCardSetByIdQuery, CardSetDto>
    {
        private readonly ICardSetRepository _repository;

        public GetCardSetByIdQueryHandler(ICardSetRepository repository)
        {
            _repository = repository;
        }
        public async Task<CardSetDto> Handle(GetCardSetByIdQuery request, CancellationToken cancellationToken)
        {
            var cardSet = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (cardSet == null)
            {
                throw new KeyNotFoundException("No card set found!");
            }

            var returnDto = new CardSetDto(
                             cardSet.Id,
                             cardSet.Name,
                             cardSet.ReleaseDate,
                             cardSet.Cards.Count);

            return returnDto;
        }
    }
}
