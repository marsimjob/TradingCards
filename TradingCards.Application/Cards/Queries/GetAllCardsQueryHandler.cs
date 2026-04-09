using MediatR;
using TradingCards.Application.Abstractions;
using TradingCards.Application.Cards.DTOs;

namespace TradingCards.Application.Cards.Queries
{
    public class GetAllCardsQueryHandler : IRequestHandler<GetAllCardsQuery, IReadOnlyList<CardDto>>
    {
        private readonly ICardRepository _repository;

        public GetAllCardsQueryHandler(ICardRepository repository)
        {
            _repository = repository;
        }
        
        public async Task<IReadOnlyList<CardDto>> Handle(GetAllCardsQuery request, CancellationToken cancellationToken)
        {
            // Get all my cards from the repository and map them to CardDto
            var cards = await _repository.GetAllAsync(cancellationToken);
            // ´Maps card to CardDto, Select() goes into a loop and creates a new CardDto for each card, then ToList() converts the result to a List<CardDto>
            return cards.Select(card => 
            new CardDto
            (
                card.Id,
                card.Name,
                card.Type.ToString(),
                card.Category.ToString(),
                card.Rarity.ToString(),
                card.Description,
                card.Price.Amount,
                card.Price.Currency)
            ).ToList();
        }
    }
}
