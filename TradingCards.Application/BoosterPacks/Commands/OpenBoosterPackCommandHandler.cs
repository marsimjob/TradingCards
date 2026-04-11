using MediatR;
using TradingCards.Application.Abstractions;

namespace TradingCards.Application.BoosterPacks.Commands
{
    public class OpenBoosterPackCommandHandler : IRequestHandler<OpenBoosterPackCommand, Guid>
    {
        private readonly IBoosterPackRepository _boosterPackRepository;

        public OpenBoosterPackCommandHandler(IBoosterPackRepository boosterPackRepository)
        {
            _boosterPackRepository = boosterPackRepository;
        }

        public async Task<Guid> Handle(OpenBoosterPackCommand request, CancellationToken cancellationToken)
        {
            var boosterPack = await _boosterPackRepository.GetByIdAsync(request.Id, cancellationToken);
            if (boosterPack == null)
            {
                throw new KeyNotFoundException($"BoosterPack with ID {request.Id} not found.");
            }

            boosterPack.Open();

            await _boosterPackRepository.UpdateAsync(boosterPack, cancellationToken);

            return boosterPack.Id;
        }
    }
}
