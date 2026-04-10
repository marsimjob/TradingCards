using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingCards.Application.CardSets.Commands
{
    public class DeleteCardSetCommand : IRequest<Unit>
    {
            public Guid Id { get; init; }
            public DeleteCardSetCommand(Guid id)
            {
                Id = id;
        }
    }
}
