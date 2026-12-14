namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RecipeFile.Read();

            bool running = true;

            RatingsFile.GetUsedID();

            do
            {
                Console.WriteLine();
                Console.WriteLine("===== RateMyRecipe =====");
                Console.WriteLine("1 - Deine Bewertungen anzeigen");
                Console.WriteLine("2 - Bewertung hinzufügen");
                Console.WriteLine("3 - Rezepte anzeigen");
                Console.WriteLine("4 - Rezept bearbeiten");
                Console.WriteLine("5 - Rezept hinzufügen");
                Console.WriteLine("0 - Beenden");
                Console.Write("Auswahl: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("===== Deine Bewertungen =====");
                        RatingsFile.ListOwnRatings();
                        break;

                    case "2":
                        RatingsFile.Read();
                        RatingsFile.AddRating();
                        break;

                    case "3":
                        Console.WriteLine("===== Rezepte =====");
                        RecipeFile.ListAllRecipes();
                        break;

                    case "4":
                        RecipeFile.EditRecipe();
                        break;

                    case "5":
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
