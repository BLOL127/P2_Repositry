using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public class RatingsFile
    {
        private static readonly string _path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "RateMyRecipe", "ratings.txt"));
        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");


            using (StreamReader sr = new StreamReader(_path))
            {
                sr.ReadLine(); // Kopfzeile überspringen

                bool found = false;

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine() ?? "";
                    string[] parts = line.Split(';');

                    if (parts.Length < 8)
                        continue;

                    found = true;



                    Console.WriteLine();

                    int recipeId = int.Parse(parts[1]);
                    Recipe? recipe = RecipleFile.FindById(recipeId);

                    if (recipe != null)
                    {
                        Console.WriteLine(recipe.Describe());
                    }
                    else
                    {
                        Console.WriteLine($"Rezept mit ID {recipeId} nicht gefunden.");
                    }

                    Console.WriteLine($"User-ID: {parts[2]}");
                    Console.WriteLine($"Bewertung: {parts[5]}");
                    Console.WriteLine($"Qualität: {parts[3]}");
                    Console.WriteLine($"Schwierigkeit: {parts[4]}");

                    if (parts[6] != "")
                        Console.WriteLine($"Zubereitungszeit: {parts[6]} Minuten");
                    else
                        Console.WriteLine("Zubereitungszeit: Nicht angegeben");

                    Console.WriteLine("--------------------------------");
                }

                if (!found)
                    Console.WriteLine("Keine Bewertungen vorhanden.");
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
    }
}
