using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Cards.DTOs;

namespace TradingCards.Application.Cards.Queries
{
    public class GetCardByIdQuery : IRequest<CardDto>
    {
        public Guid Id { get; init; }
        public GetCardByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}