using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Abstractions.Interfaces;
using TradingCards.Domain.Enums;

namespace TradingCards.Application.Cards.Commands
{
    public class CreateCardCommand : IRequest<Guid>, IHasName
    {
        public string Name { get; init; }
        public CardType Type { get; init; }
        public CardCategory Category { get; init; }
        public Rarity Rarity { get; init; }
        public string Description { get; init; }
        public decimal Price { get; init; }
        public string Currency { get; init; }

        public CreateCardCommand(string name, CardType type, CardCategory category, Rarity rarity, string description, decimal price, string currency)
        {
            Name = name;
            Type = type;
            Category = category;
            Rarity = rarity;
            Description = description;
            Price = price;
            Currency = currency;
        }
    }
}
