using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public static  class RecipleFile
    {
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "recipes.txt");
        public static List<Recipe> recipeList = new List<Recipe>();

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

        public static void Write(List<string> list)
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
            foreach (var recipe in recipeList)
            {
                if (id == recipe.RecipeId)
                    return true;
            }

            return false;
        }

        private static bool CanConvertToRecipe(string stringToConvert)
        {
            string[] properties = stringToConvert.Split(";");
            int id;
            string title;
            int cookingTime;
            int servingSize;

            if (properties.Length != 4)
                return false;

            if (!CheckIfValid(properties))
                return false;

            if (ContainsId(id))
                return false;

            title = properties[1];

            recipeList.Add(new Recipe(id, title, cookingTime, servingSize));

            return true;
        }

        private static bool CheckIfValid(string[] properties)
        {
            bool isValid = true;
            if (!int.TryParse(properties[0], out id))
                isValid = false;
            if (string.IsNullOrWhiteSpace(properties[1]))
                isValid = false;
            if (!int.TryParse(properties[2], out cookingTime))
                isValid = false;
            if (!int.TryParse(properties[3], out servingSize))
                isValid = false;

            return isValid;
        }
    }
}
