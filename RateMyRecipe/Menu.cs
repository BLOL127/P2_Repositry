
using System;
using System.Collections.Generic;

namespace RateMyRecipe
{
    public class Menu
    {
        private List<IMenuAction> _actions;
        private int _userId;

        public Menu(int userId)
        {
            _userId = userId;

            _actions = new List<IMenuAction>();
            _actions.Add(new ListAction());
            _actions.Add(new ManageAction());
            _actions.Add(new UndoAction());
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("===== RateMyRecipe =====");
                Console.WriteLine("1 - Deine Bewertungen anzeigen");
                Console.WriteLine("2 - Bewertungsdetails anzeigen");
                Console.WriteLine("3 - Bewertung hinzufügen");
                Console.WriteLine("4 - Bewertung löschen");
                Console.WriteLine("5 - Bewertungen nach Qualität sortieren");
                Console.WriteLine("6 - Rezepte anzeigen");
                Console.WriteLine("7 - Rezept bearbeiten");
                Console.WriteLine("8 - Rezept hinzufügen");
                Console.WriteLine("9 - Letzte Aktion rückgängig machen");
                Console.WriteLine("10 - Verlauf anzeigen");
                Console.WriteLine("11 - Statistik anzeigen");
                Console.WriteLine("0 - Beenden");
                Console.Write("Auswahl: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        _actions[0].Execute(_userId);
                        break;

                    case "2":
                        _actions[1].Execute(_userId);
                        break;

                    case "3":
                        RatingsFile.Read();
                        RatingsFile.AddRating(_userId);
                        break;

                    case "4":
                        RatingsFile.Read();
                        RatingsFile.DeleteRating(_userId);
                        break;

                    case "5":
                        RatingsFile.SortByQuality();
                        RatingsFile.ListAllRatings();
                        break;

                    case "6":
                        RecipeFile.Read();
                        RecipeFile.ListAllRecipes();
                        break;

                    case "7":
                        RecipeFile.Read();
                        RecipeFile.EditRecipe();
                        break;

                    case "8":
                        RecipeFile.Read();
                        RecipeFile.AddRecipe();
                        break;

                    case "9":
                        _actions[2].Execute(_userId);
                        break;

                    case "10":
                        RatingsFile.ShowHistory();
                        break;

                    case "11":
                        RatingsFile.ShowStatistics();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Programm wird beendet.");
                        break;

                    default:
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }

                Thread.Sleep(500);
            }
        }
    }
}
