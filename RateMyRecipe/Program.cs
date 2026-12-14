namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RecipeFile.Read();

            bool running = true;

            do
            {
                Console.WriteLine();
                Console.WriteLine("===== RateMyRecipe =====");
                Console.WriteLine("1 - Bewertungen anzeigen");
                Console.WriteLine("2 - Rezepte anzeigen");
                Console.WriteLine("3 - Rezept bearbeiten");
                Console.WriteLine("4 - Rezept hinzufügen");
                Console.WriteLine("0 - Beenden");
                Console.Write("Auswahl: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("===== Meine Bewertungen =====");
                        RatingsFile.ListAllRatings();
                        break;

                    case "2":
                        Console.WriteLine("===== Rezepte =====");
                        RecipeFile.ListAllRecipes();
                        break;

                    case "3":
                        RecipeFile.EditRecipe();
                        break;

                    case "4":
                        RecipeFile.Read();
                        RecipeFile.AddNewRecipe();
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
