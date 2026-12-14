using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;
using System.Text;

namespace RateMyRecipe
{
    public class RatingsFile
    {
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ratings.txt");

        public static List<Rating> ratingList = new List<Rating>();
        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            StreamReader sr = new StreamReader(_path);
            int counter = 0;

            using (sr)
            {
                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    counter++;
                    string line = sr.ReadLine()!;

                    if (!CanConvertRating(line))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"{counter}. Zeile war ungültig; Übersprungen.");
                        Console.ResetColor();
                        continue;
                    }

                    Console.WriteLine($"Zeile: {line}");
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

        private static bool CanConvertRating(string stringToConvert)
        {
            string[] properties = stringToConvert.Split(";");

            Guid id;
            int recipeId;
            int userId;
            SchoolGrade quality;
            SchoolGrade difficulty;
            string review;
            int? cookingTime;
            DateTimeOffset changedAtUtc;

            if(properties.Length != 8)
                return false;

            if (!Guid.TryParse(properties[0], out id) || !int.TryParse(properties[1], out recipeId) || !int.TryParse(properties[2], out userId) || string.IsNullOrWhiteSpace(properties[5])|| DateTimeOffset.TryParse(properties[7], out changedAtUtc))
                return false;

            if (!RecipleFile.ContainsId(recipeId))
                return false;

            if (int.TryParse(properties[6], out int time))
                cookingTime = time;
            else
                cookingTime = null;


            ratingList.Add(new Rating());
            return true;
        }
    }
}
