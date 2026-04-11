using MediatR;
using TradingCards.Application.Abstractions;

namespace TradingCards.Application.BoosterPacks.Commands
{
    public class DeleteBoosterPackCommandHandler : IRequestHandler<DeleteBoosterPackCommand, Unit>
    {
        private readonly IBoosterPackRepository _boosterPackRepository;

        public DeleteBoosterPackCommandHandler(IBoosterPackRepository boosterPackRepository)
        {
            _boosterPackRepository = boosterPackRepository;
        }

        public async Task<Unit> Handle(DeleteBoosterPackCommand request, CancellationToken cancellationToken)
        {
            var boosterPack = await _boosterPackRepository.GetByIdAsync(request.Id, cancellationToken);
            if (boosterPack == null)
            {
                throw new KeyNotFoundException($"BoosterPack with ID {request.Id} not found.");
            }

            await _boosterPackRepository.DeleteAsync(boosterPack, cancellationToken);

            return Unit.Value;
        }
    }
}
