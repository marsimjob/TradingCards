using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Abstractions;
using TradingCards.Domain.ValueObjects;

namespace TradingCards.Application.BoosterPacks.Commands
{
    public class UpdateBoosterPackCommandHandler : IRequestHandler<UpdateBoosterPackCommand, Guid>
    {
        private readonly IBoosterPackRepository _boosterPackRepository;

        public UpdateBoosterPackCommandHandler(IBoosterPackRepository boosterPackRepository) 
        {
            _boosterPackRepository = boosterPackRepository;
        }
        public async Task<Guid> Handle(UpdateBoosterPackCommand request, CancellationToken cancellationToken)
        {
            var boosterPack = await _boosterPackRepository.GetByIdAsync(request.Id, cancellationToken);

            if (boosterPack == null)
            {
                throw new KeyNotFoundException($"BoosterPack with ID {request.Id} not found.");
            }

            boosterPack.Update(request.Name, new Money(request.Price, request.Currency));
            await _boosterPackRepository.UpdateAsync(boosterPack, cancellationToken);
            return boosterPack.Id;
        }
    }
}
