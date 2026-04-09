using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingCards.Application.Cards.Commands
{
    internal class DeleteCardCommand : IRequest<Unit>
    {
        public Guid Id { get; init; }
        public DeleteCardCommand(Guid id)
        {
            Id = id;
        }
    }
}
