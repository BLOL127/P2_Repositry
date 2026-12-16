
using System;
using System.Collections.Generic;
using System.IO;

namespace RateMyRecipe
{
    public static class RecipeFile
    {
        private static readonly string _path =
            Path.Combine(AppContext.BaseDirectory, "recipes.txt");

        private static readonly string _csvFormat =
            "recipe_id;title;cooking_time;serving_size";

        public static List<Recipe> RecipeList = new List<Recipe>();

        private static UndoStack<Recipe> _recipeUndoStack =
            new UndoStack<Recipe>();

        private static Stack<string> _undoActions = new Stack<string>();

        private const int MaxHistory = 5;
        private static Queue<string> _history = new Queue<string>();

        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            RecipeList.Clear();

            using (StreamReader sr = new StreamReader(_path))
            {
                sr.ReadLine();

                int counter = 0;

                while (!sr.EndOfStream)
                {
                    counter++;
                    string line = sr.ReadLine()!;

                    if (!CanConvertToRecipe(line))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"{counter}. Zeile war ungültig; Übersprungen.");
                        Console.ResetColor();
                    }
                }
            }
        }

        public static void Write()
        {
            using (StreamWriter sw = new StreamWriter(_path))
            {
                sw.WriteLine(_csvFormat);

                foreach (Recipe recipe in RecipeList)
                    sw.WriteLine(ToCsvLine(recipe));
            }
        }

        public static bool ContainsId(int id)
        {
            foreach (Recipe recipe in RecipeList)
            {
                if (recipe.RecipeId == id)
                    return true;
            }

            return false;
        }

        public static void ListAllRecipes()
        {
            foreach (Recipe recipe in RecipeList)
                Console.WriteLine(recipe.Describe());
        }

        public static void AddRecipe()
        {
            string title;
            int cookingTime;
            int servingSize;
            bool validInput;

            Console.Write("Bitte geben Sie den Titel Ihres Rezepts ein: ");

            do
            {
                title = Console.ReadLine()!.Trim();
                validInput = !string.IsNullOrWhiteSpace(title);

                if (!validInput)
                    Console.WriteLine("Ein Titel muss eingegeben werden.");

            } while (!validInput);

            Console.Write("Bitte geben Sie die Kochzeit ein: ");

            do
            {
                validInput = int.TryParse(Console.ReadLine(), out cookingTime);

                if (!validInput || cookingTime <= 0)
                {
                    Console.WriteLine("Bitte geben Sie eine Zahl größer als 0 ein.");
                    validInput = false;
                }

            } while (!validInput);

            Console.Write("Bitte geben Sie die Anzahl an Portionen ein: ");

            do
            {
                validInput = int.TryParse(Console.ReadLine(), out servingSize);

                if (!validInput || servingSize <= 0)
                {
                    Console.WriteLine("Bitte geben Sie eine Zahl größer als 0 ein.");
                    validInput = false;
                }

            } while (!validInput);

            int newId = 1;

            foreach (Recipe recipe in RecipeList)
            {
                if (recipe.RecipeId >= newId)
                    newId = recipe.RecipeId + 1;
            }

            Recipe newRecipe =
                new Recipe(newId, title, cookingTime, servingSize);

            RecipeList.Add(newRecipe);

            _recipeUndoStack.Push(newRecipe.Clone());
            _undoActions.Push("Added");

            AddHistory($"Rezept {newId} hinzugefügt.");

            Write();
        }

        public static void EditRecipe()
        {
            Console.Write("Bitte geben Sie die ID des Rezepts ein: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Ungültige ID.");
                return;
            }

            Recipe? selectedRecipe = null;

            foreach (Recipe recipe in RecipeList)
            {
                if (recipe.RecipeId == id)
                {
                    selectedRecipe = recipe;
                    break;
                }
            }

            if (selectedRecipe == null)
            {
                Console.WriteLine("Rezept nicht gefunden.");
                return;
            }

            Console.WriteLine("Bei leerer Eingabe bleibt der alte Wert erhalten.");

            Console.Write("Neuer Titel: ");
            string newTitle = Console.ReadLine()!;

            Console.Write("Neue Kochzeit: ");
            string timeInput = Console.ReadLine()!;
            int newCookingTime = 0;

            if (!string.IsNullOrWhiteSpace(timeInput))
            {
                if (!int.TryParse(timeInput, out newCookingTime) ||
                    newCookingTime <= 0)
                {
                    Console.WriteLine("Ungültige Kochzeit.");
                    return;
                }
            }

            Console.Write("Neue Portionsgröße: ");
            string servingInput = Console.ReadLine()!;
            int newServingSize = 0;

            if (!string.IsNullOrWhiteSpace(servingInput))
            {
                if (!int.TryParse(servingInput, out newServingSize) ||
                    newServingSize <= 0)
                {
                    Console.WriteLine("Ungültige Portionsgröße.");
                    return;
                }
            }

            bool changed = false;

            if (!string.IsNullOrWhiteSpace(newTitle) ||
                newCookingTime != 0 || newServingSize != 0)
            {
                _recipeUndoStack.Push(selectedRecipe.Clone());
                _undoActions.Push("Edited");
                changed = true;
            }

            if (!string.IsNullOrWhiteSpace(newTitle))
                selectedRecipe.Title = newTitle;

            if (newCookingTime != 0)
                selectedRecipe.CookingTime = newCookingTime;

            if (newServingSize != 0)
                selectedRecipe.ServingSize = newServingSize;

            if (changed)
            {
                selectedRecipe.ChangedAtUtc = DateTime.UtcNow;
                AddHistory($"Rezept {id} bearbeitet.");
                Write();
            }
        }

        public static void UndoLastChange()
        {
            if (!_undoActions.TryPop(out string action))
            {
                Console.WriteLine("Keine Rezeptaktion zum Rückgängigmachen vorhanden.");
                return;
            }

            if (!_recipeUndoStack.TryPop(out Recipe previousRecipe))
            {
                Console.WriteLine("Kein Rezept-Snapshot vorhanden.");
                return;
            }

            for (int i = 0; i < RecipeList.Count; i++)
            {
                if (RecipeList[i].RecipeId == previousRecipe.RecipeId)
                {
                    if (action == "Added")
                    {
                        RecipeList.RemoveAt(i);
                        AddHistory($"Hinzufügen von Rezept {previousRecipe.RecipeId} rückgängig gemacht.");
                    }
                    else if (action == "Edited")
                    {
                        RecipeList[i] = previousRecipe;
                        AddHistory($"Bearbeiten von Rezept {previousRecipe.RecipeId} rückgängig gemacht.");
                    }

                    Write();
                    Console.WriteLine("Rezeptaktion rückgängig gemacht.");
                    return;
                }
            }

            Console.WriteLine("Das Rezept wurde nicht gefunden.");
        }

        public static string ToCsvLine(Recipe recipe)
        {
            return $"{recipe.RecipeId};{recipe.Title};{recipe.CookingTime};{recipe.ServingSize}";
        }

        private static bool CanConvertToRecipe(string line)
        {
            string[] properties = line.Split(';');

            if (properties.Length != 4)
                return false;

            if (!int.TryParse(properties[0], out int id))
                return false;

            if (string.IsNullOrWhiteSpace(properties[1]))
                return false;

            if (!int.TryParse(properties[2], out int cookingTime))
                return false;

            if (!int.TryParse(properties[3], out int servingSize))
                return false;

            if (ContainsId(id))
                return false;

            RecipeList.Add(new Recipe(id, properties[1], cookingTime, servingSize));
            return true;
        }

        public static void ShowHistory()
        {
            Console.WriteLine("===== Rezeptverlauf =====");

            if (_history.Count == 0)
            {
                Console.WriteLine("Noch keine Aktionen vorhanden.");
                return;
            }

            foreach (string action in _history)
                Console.WriteLine(action);
        }

        private static void AddHistory(string action)
        {
            _history.Enqueue(action);

            if (_history.Count > MaxHistory)
                _history.Dequeue();
        }
    }
}
