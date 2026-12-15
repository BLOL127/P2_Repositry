
namespace RateMyRecipe
{
    public class ManageAction : IMenuAction
    {
        public int Number => 2;
        public string Description => "Bewertungsdetails anzeigen";

        public void Execute(int userId)
        {
            RecipeFile.Read();
            RatingsFile.Read();

            List<Rating> ownRatings = new List<Rating>();

            foreach (Rating rating in RatingsFile.RatingList)
            {
                if (rating.UserId == userId)
                {
                    ownRatings.Add(rating);
                }
            }

            if (ownRatings.Count == 0)
            {
                Console.WriteLine("Keine Bewertungen vorhanden.");
                return;
            }

            Console.Write("Bitte Nummer der Bewertung eingeben: ");

            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Ungültige Eingabe.");
                return;
            }

            if (number < 1 || number > ownRatings.Count)
            {
                Console.WriteLine("Bewertung nicht gefunden.");
                return;
            }

            Rating selectedRating = ownRatings[number - 1];

            string recipeTitle = "Unbekanntes Rezept";

            foreach (Recipe recipe in RecipeFile.RecipeList)
            {
                if (recipe.RecipeId == selectedRating.RecipeId)
                {
                    recipeTitle = recipe.Title;
                    break;
                }
            }

            Console.WriteLine("===== Bewertungsdetails =====");
            Console.WriteLine($"Bewertungs-ID: {selectedRating.Id}");
            Console.WriteLine($"Rezept-ID: {selectedRating.RecipeId}");
            Console.WriteLine($"Rezepttitel: {recipeTitle}");
            Console.WriteLine($"Benutzer-ID: {selectedRating.UserId}");
            Console.WriteLine($"Qualität: {selectedRating.Quality.Describe()}");
            Console.WriteLine($"Schwierigkeit: {selectedRating.Difficulty.Describe()}");
            Console.WriteLine($"Review: {selectedRating.Review}");
            Console.WriteLine($"Kochzeit: {selectedRating.CookingTime}");
            Console.WriteLine($"Geändert am: {selectedRating.ChangedAtUtc}");
        }
    }
}
