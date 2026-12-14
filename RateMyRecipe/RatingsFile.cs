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
        private static readonly string CsvFormat = "id;recipe_id;user_id;quality;difficulty;review;own_cooking_time;changed_at_utc";

        public static List<Rating> RatingList = new List<Rating>();
        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            RatingList.Clear();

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

                foreach (var rating in RatingList)
                {
                    sw.WriteLine(ToCsvLine(rating));
                }
            }
        }

        public static void ListAllRatings()
        {
            Read();

            foreach(var rating in RatingList)
            {
                Console.WriteLine($"UserID: {rating.UserId}\nRezept: {rating.RecipeId}\nBewertung: {rating.Quality}\nKommentar: {rating.Review}\n=====");
            }
        }

        private static bool CanConvertRating(string stringToConvert)
        {
            string[] properties = stringToConvert.Split(";");

            if(properties.Length != 8)
                return false;

            if(!CheckIfValid(properties))
                return false;

            Guid id = Guid.Parse(properties[0]);
            int recipeId = int.Parse(properties[1]);
            int userId = int.Parse(properties[2]);
            int quality = int.Parse(properties[3]);
            int difficulty = int.Parse(properties[4]);
            string review = properties[5];
            int? cookingTime = null;
            DateTimeOffset changedAtUtc = DateTimeOffset.Parse(properties[7]);

            if (!RecipeFile.ContainsId(recipeId))
                return false;

            if (int.TryParse(properties[6], out int time))
                cookingTime = time;

            review = properties[5];

            RatingList.Add(new Rating(recipeId, userId, new SchoolGrade(quality), new SchoolGrade(difficulty), review, cookingTime));
            return true;
        }

        private static bool CheckIfValid(string[] properties)
        {
            bool isValid = true;

            if (!Guid.TryParse(properties[0], out Guid id))
                isValid = false;
            if (!int.TryParse(properties[1], out int recipeId))
                isValid = false;
            if (!int.TryParse(properties[2], out int userId))
                isValid = false;
            if (!int.TryParse(properties[3], out int quality))
                isValid = false;
            if (!int.TryParse(properties[4], out int difficulty))
                isValid = false;
            if (string.IsNullOrWhiteSpace(properties[5]))
                isValid = false;
            if (!DateTimeOffset.TryParse(properties[7], out DateTimeOffset changedAtUtc))
                isValid = false;

            return isValid;
        }

        public static string ToCsvLine(Rating rating)
        {
            string csvLine = $"{rating.Id};{rating.RecipeId};{rating.UserId}; {rating.Quality.Value}; {rating.Difficulty.Value};{rating.Review};{rating.CookingTime}";

            return csvLine;
        }
    }
}
