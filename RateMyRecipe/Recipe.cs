using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    internal class Recipe : Entity
    {
        public int RecipeId { get; private set; }
        public string Title { get; private set; }
        public int CookingTime { get; private set; }
        public int ServingSize { get; private set; }

        public Recipe(int recipeId, string title, int cookingTime, int servingSize)
        {
            RecipeId = recipeId;
            Title = title;
            CookingTime = cookingTime;
            ServingSize = servingSize;
        }

        public override string Describe()
        {
            return $"Rezept: {Title} (ID: {RecipeId})\n" +
                   $"Zubereitungszeit: {CookingTime} Minuten\n" +
                   $"Portionen: {ServingSize}";
        }
    }
}
