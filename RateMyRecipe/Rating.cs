using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    internal class Rating
    {
        public Guid Id { get; private set; }
        public int RecipeId { get; private set; }
        public int UserId { get; private set; }
        public SchoolGrade Quality { get; private set; }
        public SchoolGrade Difficulty { get; private set; }
        public string Review { get; private set; }
        public int? CookingTime { get; private set; }
        public DateTimeOffset ChangedAtUtc { get; private set; }
    }
}
