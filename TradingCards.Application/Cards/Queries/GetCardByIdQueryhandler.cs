using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Application.Cards.DTOs;

namespace TradingCards.Application.Cards.Queries;
public class GetCardByIdQueryHandler : IRequestHandler<GetCardByIdQuery, CardDto>
{
    private readonly ICardRepository _repository;

    public GetCardByIdQueryHandler(ICardRepository repository)
    {
        _repository = repository;
    }

    public async Task<CardDto> Handle(GetCardByIdQuery request, CancellationToken cancellationToken)
    {
        var card = await _repository.GetByIdAsync(request.Id, cancellationToken);

        return new CardDto(
            card.Id,
            card.Name,
            card.Type.ToString(),
            card.Category.ToString(),
            card.Rarity.ToString(),
            card.Description,
            card.Price.Amount,
            card.Price.Currency);
    }
}
