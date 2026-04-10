using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Cards.DTOs;

namespace TradingCards.Application.CardSets.DTOs
{
    public record CardSetDto(
        Guid Id,
        string Name,
        DateTime ReleaseDate,
        int CardCount);
}
