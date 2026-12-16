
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
                Console.WriteLine("===== RateMyRecipe =====");
                Console.WriteLine("1 - Bewertungen");
                Console.WriteLine("2 - Rezepte");
                Console.WriteLine("3 - Qualität/Schwierigkeit Statistik");
                Console.WriteLine("4 - Aktionen");
                Console.WriteLine("0 - Beenden");
                Console.Write("Auswahl: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        OpenRatingsMenu();
                        break;

                    case "2":
                        OpenRecipeMenu();
                        break;

                    case "3":
                        RatingsFile.ShowStatistics();
                        break;

                    case "4":
                        OpenActionLastMenu();
                        break;

                    case "0":
                        Console.WriteLine("Program wird beendet.");
                        return;


                    default:
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }

                Thread.Sleep(500);
                Console.WriteLine("\nBitte drücke eine Taste um weiterzumachen.");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private void OpenRatingsMenu()
        {
            Console.WriteLine("\n===== Bewertungen =====");
            Console.WriteLine("1 - Eigene Bewertungen anzeigen");
            Console.WriteLine("2 - Bewertungen eines Rezepts anzeigen");
            Console.WriteLine("3 - Bewertungsdetails anzeigen");
            Console.WriteLine("4 - Bewertung hinzufügen");
            Console.WriteLine("5 - Bewertung bearbeiten");
            Console.WriteLine("6 - Bewertung löschen");
            Console.WriteLine("7 - Bewertungen sotieren");


            string choice = Console.ReadLine() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    _actions[0].Execute(_userId);
                    break;

                case "2":
                    RatingsFile.Read();
                    RatingsFile.ListAllRatingsWithId();
                    break;

                case "3":
                    _actions[1].Execute(_userId);
                    break;

                case "4":
                    RatingsFile.Read();
                    RatingsFile.AddRating(_userId);
                   
                    break;

                case "5":
                    RatingsFile.Read();
                    RatingsFile.EditRating(_userId);
                    break;

                case "6":
                    RatingsFile.Read();
                    RatingsFile.DeleteRating(_userId);
                    break;

                case "7":
                    OpenSortMenu();
                    break;

                default:
                    Console.Clear();
                    return;
            }
        }

        private void OpenRecipeMenu()
        {
            Console.WriteLine("\n===== Rezepte =====");
            Console.WriteLine("1 - Rezepte anzeigen");
            Console.WriteLine("2 - Rezept bearbeiten");
            Console.WriteLine("3 - Rezept hinzufügen");
            Console.WriteLine("4 - Rezeptstatistik");

            string choice = Console.ReadLine() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    RecipeFile.Read();
                    RecipeFile.ListAllRecipes();
                    break;

                case "2":
                    RecipeFile.Read();
                    RecipeFile.EditRecipe();
                    break;

                case "3":
                    RecipeFile.Read();
                    RecipeFile.AddRecipe();
                    break;

                case "4":
                    RatingsFile.ShowStatistics();
                    break;

                default:
                    Console.Clear();
                    return;
            }
        }

        private void OpenActionLastMenu()
        {
            Console.WriteLine("\n===== Aktionen =====");
            Console.WriteLine("1 - Letzte Aktion rückgängig machen");
            Console.WriteLine("2 - Aktionsverlauf");

            string choice = Console.ReadLine() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    _actions[2].Execute(_userId);
                    break;

                case "2":
                    RatingsFile.ShowHistory();
                    break;

                default:
                    Console.Clear();
                    return;
            }
        }

        private void OpenSortMenu()
        {
            Console.WriteLine("\n===== Sotieren =====");
            Console.WriteLine("1 - Nach Qualität sotieren");
            Console.WriteLine("2 - Nach Datum sotieren");

            string choice = Console.ReadLine() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    RatingsFile.SortByQuality();
                    break;

                case "2":
                    RatingsFile.SortByNewest();
                    break;

                default:
                    Console.Clear();
                    return;
            }
        }
    }
}
