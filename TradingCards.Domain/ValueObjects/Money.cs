using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingCards.Domain.ValueObjects
{
    public record Money
    {
        public decimal Amount { get; init; }
        public string Currency { get; init; }   

        public Money(decimal amount, string currency)
        {
            if(amount < 0)
                throw new ArgumentException("Amount cannot be negative.", nameof(amount));
            if(string.IsNullOrWhiteSpace(currency))
                Amount = amount;
               Currency = currency;
        }

        private Money() { } // EF Core requires a parameterless constructor for materialization (private precents it from being used outside of EF Core)
    }
}
