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

        // Konstruktor für eine Kopie mit derselben Entity-ID und Zeit
        public Recipe(Guid id, DateTime changedAtUtc, int recipeId,
            string title, int cookingTime, int servingSize)
            : base(id, changedAtUtc)
        {
            RecipeId = recipeId;
            Title = title;
            CookingTime = cookingTime;
            ServingSize = servingSize;
        }

        public Recipe Clone()
        {
            return new Recipe(Id, ChangedAtUtc, RecipeId, Title,
                CookingTime, ServingSize);
        }
        public override string Describe()
        {
            return $"Titel: {Title,-20}\t{$"(ID: {RecipeId})"}\n" +
                   $"Zubereitungszeit: {CookingTime} Minuten\n" +
                   $"Portionen: {ServingSize}\n";

        }
    }
}
