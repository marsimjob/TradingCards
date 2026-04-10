using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.CardSets.DTOs;

namespace TradingCards.Application.CardSets.Queries
{
    public class GetAllCardSetQuery : IRequest<IReadOnlyList<CardSetDto>>
    {
    }
}
