using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public static class RecipleFile
    {
        private static readonly string _path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "RateMyRecipe", "recipes.txt"));

        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            StreamReader sr = new StreamReader(_path);
            int counter = 0;
            using (sr)
            {
                while (!sr.EndOfStream)
                {
                    counter++;
                    Console.WriteLine($"{counter}. Zeile: {sr.ReadLine()}");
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
        internal static Recipe? FindById(int recipeId)
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            using (StreamReader sr = new StreamReader(_path))
            {
                // Kopfzeile überspringen
                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine() ?? "";
                    string[] parts = line.Split(';');

                    if (parts.Length < 4)
                        continue;

                    int id = int.Parse(parts[0]);

                    if (id == recipeId)
                    {
                        int cookingTime = int.Parse(parts[2]);
                        int servingSize = int.Parse(parts[3]);

                        return new Recipe(
                            id,
                            parts[1],
                            cookingTime,
                            servingSize);
                    }
                }
            }

            return null;
        }
    }
}
