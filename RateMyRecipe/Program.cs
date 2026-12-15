namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            int userId = RatingsFile.GetUserID();
            if (userId == 0)
                return;

            RecipeFile.Read();
            RatingsFile.Read();

            do
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("===== RateMyRecipe =====");
                Console.WriteLine("1 - Deine Bewertungen anzeigen");
                Console.WriteLine("2 - Bewertung hinzufügen");
                Console.WriteLine("3 - Bewertung löschen");
                Console.WriteLine("4 - Bewertungen nach Qualität sotieren");
                Console.WriteLine("5 - Rezepte anzeigen");
                Console.WriteLine("6 - Rezept bearbeiten");
                Console.WriteLine("7 - Rezept hinzufügen");
                Console.WriteLine("0 - Beenden");
                Console.Write("Auswahl: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("===== Deine Bewertungen =====");
                        RatingsFile.ListOwnRatings(userId);
                        break;

                    case "2":
                        RatingsFile.Read();
                        RatingsFile.AddRating(userId);
                        break;

                    case "3":
                        RatingsFile.Read();
                        RatingsFile.DeleteRating(userId);
                        break;

                    case "4":
                        RatingsFile.SortByQuality();
                        RatingsFile.ListAllRatings();
                        break;

                    case "5":
                        Console.WriteLine("===== Rezepte =====");
                        RecipeFile.ListAllRecipes();
                        break;

                    case "6":
                        RecipeFile.EditRecipe();
                        break;

                    case "7":
                        RecipeFile.Read();
                        RecipeFile.AddRecipe();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Programm wird beendet.");
                        break;

                    default:
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }
            }
            while (running);
            Console.WriteLine();
        }
    }
}
