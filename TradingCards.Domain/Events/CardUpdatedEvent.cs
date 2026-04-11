using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingCards.Domain.Events
{
    public record CardUpdatedEvent : DomainEvent
    {
     public Guid CardId{ get; set; }

        public CardUpdatedEvent(Guid id)
        {
              CardId = id;
        }
    }
}
