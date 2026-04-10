using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Abstractions;

namespace TradingCards.Application.CardSets.Commands
{
    public class UpdateCardSetCommandHandler : IRequestHandler<UpdateCardSetCommand, Guid>
    {
        private readonly ICardSetRepository _repository;
        public UpdateCardSetCommandHandler(ICardSetRepository repository)
        {
            _repository = repository;
        }
        public async Task<Guid> Handle(UpdateCardSetCommand request, CancellationToken cancellationToken)
        {
            // Find the existing card set by ID
            var cardSet = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if(cardSet == null) 
            {
                throw new KeyNotFoundException($"Card set with ID {request.Id} not found.");
            }
            // Update the properties of the card set with the new values from the request, UpdateAsync
            cardSet.Update(request.Name, request.ReleaseDate);
            await _repository.UpdateAsync(cardSet, cancellationToken);
            // Save changes
            
            return request.Id;
        }
    }
}