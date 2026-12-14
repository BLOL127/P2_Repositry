using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public abstract class Entity
    {
        public Guid Id { get; private set; }
        public DateTime ChangedAtUtc { get; private set; }

        public Entity()
        {
            Id = Guid.NewGuid();
            ChangedAtUtc = DateTime.Now;
        }

        public virtual string Describe()
        {
            return $"ID: {Id}, Geändert am: {ChangedAtUtc}";
        }
    }
}
