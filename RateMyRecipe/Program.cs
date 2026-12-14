namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //RecipleFile.Read();

            bool running = true;

            do
            {
                Console.WriteLine();
                Console.WriteLine("===== RateMyRecipe =====");
                Console.WriteLine("1 - Bewertungen anzeigen");
                Console.WriteLine("0 - Beenden");
                Console.Write("Auswahl: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("===== Meine Bewertungen =====");
                        RatingsFile.Read();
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
