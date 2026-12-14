using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    internal class Rating : Entity
    {
        //public Guid Id { get; private set; }
        public int RecipeId { get; private set; }
        public int UserId { get; private set; }
        public SchoolGrade Quality { get; private set; }
        public SchoolGrade Difficulty { get; private set; }
        public string Review { get; private set; }
        public int? CookingTime { get; private set; }
        //public DateTimeOffset ChangedAtUtc { get; private set; }

        public Rating(int recipeId, int userId, SchoolGrade quality, SchoolGrade difficulty, string review, int? cookingTime)

        {
            if (string.IsNullOrWhiteSpace(review))
            {
                throw new ArgumentException("Review darf nicht leer sein.");
            }

            if (cookingTime.HasValue && cookingTime.Value <= 0)
            {
                throw new ArgumentException(
                    "CookingTime muss größer als 0 sein.");
            }

            RecipeId = recipeId;
            UserId = userId;
            Quality = quality;
            Difficulty = difficulty;
            Review = review;
            CookingTime = cookingTime;
        }

        public override string Describe()
        {
            return $"Bewertung für Rezept {RecipeId}: {Review}";
        }

        public Rating Clone()
        {
            return new Rating(RecipeId, UserId, Quality, Difficulty, Review, CookingTime);
        }


    }
}