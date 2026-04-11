using MediatR;
using Microsoft.Extensions.Logging;
using TradingCards.Domain.Events;

namespace TradingCards.Application.EventHandler
{
    public class BoosterPackOpenedEventHandler : INotificationHandler<BoosterPackOpenedEvent>
    {
        private readonly ILogger _logger;

        public BoosterPackOpenedEventHandler(ILogger logger)
        {
            _logger = logger;
        }

        public Task Handle(BoosterPackOpenedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Booster pack {BoosterPackId} opened", notification.BoosterPackId);
            return Task.CompletedTask;
        }
    }
}
