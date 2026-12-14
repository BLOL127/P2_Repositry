using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public readonly struct SchoolGrade
    {
        public int Value { get; }
        public SchoolGrade(int value)
        {
            if (value < 1 || value > 5)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Die Note muss zwischen 1 und 5 liegen.");
            }

            Value = value;
        }

        public string Describe()
        {
            return Value switch
            {
                1 => "1 – Sehr gut",
                2 => "2 – Gut",
                3 => "3 – Befriedigend",
                4 => "4 – Genügend",
                5 => "5 – Nicht genügend",
                _ => "Ungültige Note"
            };
        }

        public override string ToString()
        {
            return Describe();
        }

    }
}
