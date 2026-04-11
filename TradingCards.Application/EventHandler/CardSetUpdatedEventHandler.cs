using MediatR;
using Microsoft.Extensions.Logging;
using TradingCards.Domain.Events;

namespace TradingCards.Application.EventHandler
{
    public class CardSetUpdatedEventHandler : INotificationHandler<CardSetUpdatedEvent>
    {
        private readonly ILogger<CardSetUpdatedEventHandler> _logger;

        public CardSetUpdatedEventHandler(ILogger<CardSetUpdatedEventHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(CardSetUpdatedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation("CardSet {CardSetId} was updated at {OccurredOn}",
                notification.CardSetId, notification.OccurredOn);
            return Task.CompletedTask;
        }
    }

}
