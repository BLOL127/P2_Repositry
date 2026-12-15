
namespace RateMyRecipe
{
    public class ListAction : IMenuAction
    {
        public int Number => 1;
        public string Description => "Deine Bewertungen anzeigen";

        public void Execute(int userId)
        {
            RecipeFile.Read();
            RatingsFile.Read();

            Console.WriteLine("===== Deine Bewertungen =====");

            int number = 1;

            foreach (Rating rating in RatingsFile.RatingList)
            {
                if (rating.UserId == userId)
                {
                    if(number == 1)
                        Console.WriteLine($"{"Nr.",-3}|{"Rezept Titel",-20}|{"Qualität",-19}|{"Kommentar",-40}|{"Letze Änderung"}");

                    string recipeTitle = "Unbekanntes Rezept";

                    foreach (Recipe recipe in RecipeFile.RecipeList)
                    {
                        if (recipe.RecipeId == rating.RecipeId)
                        {
                            recipeTitle = recipe.Title;
                            break;
                        }
                    }

                    string review = rating.WrapReview();

                    if (review.Length > 40)
                    {
                        review = review.Substring(0, 40);
                    }

                    Console.WriteLine(
                        $"{number, -3}|{recipeTitle, - 20}|{rating.Quality.Describe(),-19}|{review,-40}|{rating.ConvertTimeToAgoText(rating.ChangedAtUtc)}");

                    number++;
                }
            }

            if (number == 1)
            {
                Console.WriteLine("Du hast noch keine Bewertungen.");
            }
        }
    }
}
