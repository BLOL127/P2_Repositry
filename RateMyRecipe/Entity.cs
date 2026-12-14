using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    abstract class Entity
    {
        public Guid Id { get; private set; }
        public DateTimeOffset ChangedAtUtc { get; private set; }

        protected Entity()
        {
            Id = Guid.NewGuid();
            ChangedAtUtc = DateTimeOffset.UtcNow;
        }

        public virtual string Describe()
        {
            return $"ID: {Id}, Geändert am: {ChangedAtUtc}";
        }
    }
}
