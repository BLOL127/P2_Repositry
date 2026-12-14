using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public static  class RecipeFile
    {
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "recipes.txt");
        public static List<Recipe> RecipeList = new List<Recipe>();

        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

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

        public static void Write(List<Recipe> list)
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            StreamWriter sw = new StreamWriter(_path);

            using (sw)
            {
                foreach (var item in list)
                {
                    sw.WriteLine(item);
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
            foreach(var recipe in RecipeList)
            {
                Console.WriteLine(recipe.Describe());
            }
        }

        public static void EditRecipe(int id)
        {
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
            } while (!int.TryParse(userInput, out newCookingTime) || newCookingTime > 0);

            Console.WriteLine("Bitte geben Sie die neue Portionsgröße ein. Bei leerer Eingabe bleibt die Portionsgröße gleich.");
            do
            {
                userInput = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(userInput))
                    break;
            } while (!int.TryParse(userInput, out newServingSize) || newServingSize > 0);

            foreach (var recipe in RecipeList)
            {
                if (id == recipe.RecipeId)
                {
                    if (!string.IsNullOrWhiteSpace(newTitle))
                        recipe.Title = userInput;
                    if(newCookingTime != 0)
                        recipe.CookingTime = newCookingTime;
                    if (newServingSize != 0)
                        recipe.ServingSize = newServingSize;

                    break;
                }
            }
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
    }
}
