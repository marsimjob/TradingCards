using MediatR;
using Microsoft.Extensions.Logging;
using TradingCards.Domain.Events;

namespace TradingCards.Application.EventHandler
{
    public class CardUpdatedEventHandler : INotificationHandler<CardUpdatedEvent>
    {
        private readonly ILogger<CardUpdatedEventHandler> _logger;

        public CardUpdatedEventHandler(ILogger<CardUpdatedEventHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(CardUpdatedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Card {CardId} was updated at {OccurredOn}",
                notification.CardId, notification.OccurredOn);
            return Task.CompletedTask;
        }
    }

}
