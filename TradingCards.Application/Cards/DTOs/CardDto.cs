using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingCards.Application.Cards.DTOs
{
    public record CardDto(
               Guid Id,
               string Name,
               string Type,
               string Category,
               string Rarity,
               string Description,
               decimal Price,
               string Currency);
}
