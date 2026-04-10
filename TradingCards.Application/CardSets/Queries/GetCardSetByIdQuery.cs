using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.CardSets.DTOs;

namespace TradingCards.Application.CardSets.Queries
{
    public class GetCardSetByIdQuery : IRequest<CardSetDto>
    {
        public Guid Id { get; set; }

        GetCardSetByIdQuery(Guid id) 
        {
           Id = id;
        }
    }
}
