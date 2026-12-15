using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public abstract class Entity
    {
        public Guid Id;
        public DateTime ChangedAtUtc;

        public Entity()
        {
            Id = Guid.NewGuid();
            ChangedAtUtc = DateTime.UtcNow;
        }

        public Entity(Guid id, DateTime changedAtUtc)
        {
            Id = id;
            ChangedAtUtc = changedAtUtc;
        }

        protected void UpdateChangedAtUtc()
        {
            ChangedAtUtc = DateTime.UtcNow;
        }

        public virtual string Describe()
        {
            return $"ID: {Id}, Geändert am: {ChangedAtUtc}";
        }
    }
}
