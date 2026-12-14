
using System;
using System.Collections.Generic;
using System.IO;

namespace RateMyRecipe
{
    public class RatingsFile
    {
        private static readonly string _path = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "..",
                "RateMyRecipe",
                "ratings.txt"
            )
        );

        private static readonly string CsvFormat =
            "id;recipe_id;user_id;quality;difficulty;review;own_cooking_time;changed_at_utc";

        public static List<Rating> ratingList = new List<Rating>();

        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            ratingList.Clear();

            using (StreamReader sr = new StreamReader(_path))
            {
                sr.ReadLine();

                int counter = 0;

                while (!sr.EndOfStream)
                {
                    counter++;
                    string line = sr.ReadLine() ?? "";

                    if (!CanConvertRating(line))
                    {
                        Console.WriteLine(
                            $"{counter}. Zeile war ungültig; Übersprungen."
                        );
                    }
                }
            }
        }

        public static void Write()
        {
            using (StreamWriter sw = new StreamWriter(_path))
            {
                sw.WriteLine(CsvFormat);

                foreach (Rating rating in ratingList)
                {
                    sw.WriteLine(ToCsvLine(rating));
                }
            }
        }

        public static void ListAllRatings()
        {
            RecipeFile.Read();
            Read();

            foreach (Rating rating in ratingList)
            {
                Console.WriteLine(
                    $"UserID: {rating.UserId}\n" +
                    $"Rezept: {rating.RecipeId}\n" +
                    $"Bewertung: {rating.Quality}\n" +
                    $"Kommentar: {rating.Review}\n" +
                    "====="
                );
            }
        }

        private static bool CanConvertRating(string line)
        {
            string[] properties = line.Split(';');

            if (properties.Length != 8)
                return false;

            if (!CheckIfValid(properties))
                return false;

            int recipeId = int.Parse(properties[1]);
            int userId = int.Parse(properties[2]);
            int quality = int.Parse(properties[3]);
            int difficulty = int.Parse(properties[4]);

            if (!RecipeFile.ContainsId(recipeId))
                return false;

            int? cookingTime = null;

            if (!string.IsNullOrWhiteSpace(properties[6]))
            {
                if (!int.TryParse(properties[6], out int time))
                    return false;

                cookingTime = time;
            }

            ratingList.Add(
                new Rating(
                    recipeId,
                    userId,
                    new SchoolGrade(quality),
                    new SchoolGrade(difficulty),
                    properties[5],
                    cookingTime
                )
            );

            return true;
        }

        private static bool CheckIfValid(string[] properties)
        {
            if (!Guid.TryParse(properties[0], out Guid id))
                return false;

            if (!int.TryParse(properties[1], out int recipeId))
                return false;

            if (!int.TryParse(properties[2], out int userId))
                return false;

            if (!int.TryParse(properties[3], out int quality))
                return false;

            if (!int.TryParse(properties[4], out int difficulty))
                return false;

            if (string.IsNullOrWhiteSpace(properties[5]))
                return false;

            if (!DateTimeOffset.TryParse(properties[7], out DateTimeOffset changedAtUtc))
                return false;

            if (quality < 1 || quality > 5)
                return false;

            if (difficulty < 1 || difficulty > 5)
                return false;

            return true;
        }

        public static string ToCsvLine(Rating rating)
        {
            return $"{rating.Id};{rating.RecipeId};{rating.UserId};" +
                   $"{rating.Quality.Value};{rating.Difficulty.Value};" +
                   $"{rating.Review};{rating.CookingTime};{rating.ChangedAtUtc}";
        }
    }
}
