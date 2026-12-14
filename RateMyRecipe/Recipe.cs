using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public class Recipe : Entity
    {
        public int RecipeId;
        public string Title;
        public int CookingTime;
        public int ServingSize;

        public Recipe(int recipeId, string title, int cookingTime, int servingSize)
        {
            RecipeId = recipeId;
            Title = title;
            CookingTime = cookingTime;
            ServingSize = servingSize;
        }

        public override string Describe()
        {
            return $"=====\n" + 
                   $"Rezept: {Title} (ID: {RecipeId})\n" +
                   $"Zubereitungszeit: {CookingTime} Minuten\n" +
                   $"Portionen: {ServingSize}";
        }
    }
}
