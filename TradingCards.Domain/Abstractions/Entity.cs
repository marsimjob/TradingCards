using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingCards.Domain.Abstractions
{
    public abstract class Entity
    {
        // The id of the entity, it is a Guid to ensure uniqueness across different entities and systems
        public Guid Id { get;  private set; } // Private set to prevent external modification of the id, it can only be set through the constructor
        protected Entity(Guid id)
        {
            // We use Globally Unique Identifiers to generat a random a 128-bit value. Better security and uniquness.
            Id = id;
        }
        // second constructor for when we want to create a new entity without providing an id, it will generate a new id for us
        protected Entity() { }
    }
}
