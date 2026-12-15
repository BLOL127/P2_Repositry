using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace RateMyRecipe
{
    public static class RecipeFile
    {
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "recipes.txt");
        public static List<Recipe> RecipeList = new List<Recipe>();
        private static UndoStack<Recipe> _recipeUndoStack = new UndoStack<Recipe>();
        private static readonly string CsvFormat = "recipe_id;title;cooking_time;serving_size";

        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            RecipeList.Clear();

            StreamReader sr = new StreamReader(_path);
            int counter = 0;
            using (sr)
            {
                sr.ReadLine(); //Überspringt die Kopfzeile (Formatierungsangabe)

                while (!sr.EndOfStream)
                {
                    counter++;
                    string line = sr.ReadLine()!;

                    if (!CanConvertToRecipe(line))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"{counter}. Zeile war ungültig; Übersprungen.");
                        Console.ResetColor();
                        continue;
                    }

                }
            }
        }

        public static void Write()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            StreamWriter sw = new StreamWriter(_path);

            using (sw)
            {
                sw.WriteLine(CsvFormat);

                foreach (var recipe in RecipeList)
                {
                    sw.WriteLine(ToCsvLine(recipe));
                }
            }

        }

        public static bool ContainsId(int id)
        {
            foreach (var recipe in RecipeList)
            {
                if (id == recipe.RecipeId)
                    return true;
            }

            return false;
        }

        public static void ListAllRecipes()
        {
            foreach (var recipe in RecipeList)
            {
                Console.WriteLine(recipe.Describe());
            }
        }

        public static void EditRecipe()
        {
            int id;
            bool validInput;

            Console.Write("Bitte geben Sie die ID des Rezepts ein: ");
            validInput = int.TryParse(Console.ReadLine()!, out id);

            if (!validInput)
            {
                Console.WriteLine("Bitte geben Sie eine Zahl ein, die größer als 0 ist.");
                return;
            }


            if (!ContainsId(id))
                return;

            string userInput;
            string newTitle;
            int newCookingTime = 0;
            int newServingSize = 0;

            Console.WriteLine("Bitte geben Sie den neuen Titel des Rezepts ein. Bei leerer Eingabe bleibt der Titel gleich.");
            newTitle = Console.ReadLine()!;

            Console.WriteLine("Bitte geben Sie die neue Kochzeit ein. Bei leerer Eingabe bleibt die Kochzeit gleich.");
            do
            {
                userInput = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(userInput))
                    break;

            } while (!int.TryParse(userInput, out newCookingTime) && newCookingTime > 0);

            Console.WriteLine("Bitte geben Sie die neue Portionsgröße ein. Bei leerer Eingabe bleibt die Portionsgröße gleich.");
            do
            {
                userInput = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(userInput))
                    break;

            } while (!int.TryParse(userInput, out newServingSize) && newServingSize > 0);

            foreach (var recipe in RecipeList)
            {
                if (id == recipe.RecipeId)
                {
                    _recipeUndoStack.Push(recipe.Clone());
                    if (!string.IsNullOrWhiteSpace(newTitle))
                        recipe.Title = newTitle;
                    if (newCookingTime != 0)
                        recipe.CookingTime = newCookingTime;
                    if (newServingSize != 0)
                        recipe.ServingSize = newServingSize;
                    RatingsFile.RegisterRecipeEdit();
                    break;
                }
            }

            Write();
        }

        public static void AddRecipe()
        {
            string title;
            int cookingTime;
            int servingSize;
            bool validInput = false;

            Console.Write("Bitte geben Sie den Titel Ihres Rezepts ein: ");
            do
            {
                title = Console.ReadLine()!.Trim();
                validInput = !string.IsNullOrWhiteSpace(title);

                if (!validInput)
                    Console.WriteLine("Ein Titel muss eingegeben werden.");

            } while (!validInput);

            Console.Write("Bitte geben Sie die Kochzeit (in Minuten) ein: ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out cookingTime);

                if (!validInput)
                    Console.WriteLine("Bitte geben Sie eine Zahl ein, die größer als 0 ist.");

            } while (!validInput && cookingTime < 0);

            Console.Write("Bitte geben Sie die Anzahl an Portionen ein: ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out servingSize);

                if (!validInput)
                    Console.WriteLine("Bitte geben Sie eine Zahl ein, die größer als 0 ist.");

            } while (!validInput && servingSize < 0);

            Recipe newRecipe = new Recipe(RecipeList.Count + 1, title, cookingTime, servingSize);

            RecipeList.Add(newRecipe);

            RatingsFile.RegisterRecipeAdd(newRecipe.RecipeId);


            Write();
        }

        public static string ToCsvLine(Recipe recipe)
        {
            string csvLine = $"{recipe.RecipeId};{recipe.Title};{recipe.CookingTime};{recipe.ServingSize}";

            return csvLine;
        }

        private static bool CanConvertToRecipe(string stringToConvert)
        {
            string[] properties = stringToConvert.Split(";");

            if (properties.Length != 4)
                return false;

            if (!CheckIfValid(properties))
                return false;

            int id = int.Parse(properties[0]);
            string title = properties[1];
            int cookingTime = int.Parse(properties[2]);
            int servingSize = int.Parse(properties[3]);

            if (ContainsId(id))
                return false;

            RecipeList.Add(new Recipe(id, title, cookingTime, servingSize));

            return true;
        }

        private static bool CheckIfValid(string[] properties)
        {
            bool isValid = true;
            if (!int.TryParse(properties[0], out int id))
                isValid = false;
            if (string.IsNullOrWhiteSpace(properties[1]))
                isValid = false;
            if (!int.TryParse(properties[2], out int cookingTime))
                isValid = false;
            if (!int.TryParse(properties[3], out int servingSize))
                isValid = false;

            return isValid;
        }
        public static void UndoLastRecipeEdit()
        {
            if (!_recipeUndoStack.TryPop(out Recipe oldRecipe))
            {
                Console.WriteLine("Es gibt keine Rezeptänderung zum Rückgängigmachen.");
                return;
            }

            for (int i = 0; i < RecipeList.Count; i++)
            {
                if (RecipeList[i].RecipeId == oldRecipe.RecipeId)
                {
                    RecipeList[i] = oldRecipe;
                    Write();
                    Console.WriteLine("Die letzte Rezeptänderung wurde rückgängig gemacht.");
                    return;
                }
            }

            Console.WriteLine("Das Rezept konnte nicht gefunden werden.");
        }
        public static void UndoLastRecipeAdd()
        {
            if (RecipeList.Count == 0)
            {
                Console.WriteLine("Kein Rezept zum Entfernen vorhanden.");
                return;
            }

            RecipeList.RemoveAt(RecipeList.Count - 1);

            Write();

            Console.WriteLine("Hinzufügen des Rezepts rückgängig gemacht.");
        }
    }
}
