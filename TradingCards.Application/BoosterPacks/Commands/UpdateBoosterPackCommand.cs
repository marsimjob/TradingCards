using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Abstractions.Interfaces;
using TradingCards.Domain.ValueObjects;

namespace TradingCards.Application.BoosterPacks.Commands
{
    public class UpdateBoosterPackCommand : IRequest<Guid>, IHasId, IHasName
    {
        public Guid Id { get; init; }

        public string Name { get; init; }
        public decimal Price { get; init; }
        public string Currency {  get; init; }

        public UpdateBoosterPackCommand(Guid id, string name, decimal price, string currency)
        {
            Id = id;
            Name = name;
            Price = price;
            Currency = currency;
        }
    }
}
