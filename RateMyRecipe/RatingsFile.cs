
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

        public static int UserID { get; private set; } = 0;

        public static List<Rating> RatingList = new List<Rating>();
        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            RecipeFile.Read();
            RatingList.Clear();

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

            foreach(var rating in RatingList)
            {
                Console.WriteLine($"User ID: {rating.UserId}\nRezept: {rating.RecipeId}\nBewertung: {rating.Quality}\nKommentar: {rating.Review}\n=====");
            }
        }

        public static void ListOwnRatings(int userId)
        {
            RecipeFile.Read();
            Read();

            foreach(var rating in RatingList)
            {
                if(rating.UserId == userId)
                    Console.WriteLine($"Bewertungs ID: {rating.Id}\nUser ID: {rating.UserId}\nRezept: {rating.RecipeId}\nBewertung: {rating.Quality}\nKommentar: {rating.Review}\n=====");
            }
        }

        public static void AddRating(int userdId)
        {
            bool validInput;
            int recipteId;
            int quality;
            int difficulty;
            string review;
            int ownCookingTime;

            Console.Write("Bitte geben Sie die ID des Rezepts ein, welches Sie bewerten wollen: ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out recipteId);

                if (!validInput || !RecipeFile.ContainsId(recipteId))
                    Console.WriteLine("Errormeldung...");

            } while (!validInput || recipteId < 0);

            Console.Write("Bitte geben Sie die Qualität des Rezepts ein (1 - Sehr Gut, 5 - Nicht Genügend): ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out quality);

                if (!validInput)
                    Console.WriteLine("Errormeldung...");

                if (!(quality > 0 && quality < 6))
                    validInput = false;

            } while (!validInput);

            Console.Write("Bitte geben Sie die Schwierigkeit des Rezepts ein (1 - Sehr Gut, 5 - Nicht Genügend): ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out difficulty);

                if (!validInput)
                    Console.WriteLine("Errormeldung...");

                if (!(difficulty > 0 && difficulty < 6))
                    validInput = false;

            } while (!validInput);

            Console.Write("Bitte geben Sie einen Kommentar ein: ");
            do
            {
                review = Console.ReadLine()!.Trim();
            } while (string.IsNullOrWhiteSpace(review));

            Console.Write("Bitte geben Sie Ihre Kochzeit ein: ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out ownCookingTime);

                if (!validInput)
                    Console.WriteLine("Errormeldung...");

            } while (!validInput || ownCookingTime <= 0);

            RatingList.Add(new Rating(recipteId, userdId, new SchoolGrade(quality), new SchoolGrade(difficulty), review, ownCookingTime));

            Write();
        }

        public static void DeleteRating(int userId)
        {
            string userInput;
            Guid deletionGuid;

            Console.Write("Bitte geben Sie die Kommentar ID ein, von der Bewertung die Sie löschen wollen: ");
            userInput = Console.ReadLine()!.Trim();

            if(!Guid.TryParse(userInput, out deletionGuid) || !DoesGuidExist(deletionGuid))
            {
                Console.WriteLine("Keine Valid Kommentar ID.");
                return;
            }

            for(int i = 0; i < RatingList.Count; i++)
            {
                if (RatingList[i].Id == deletionGuid && RatingList[i].UserId == userId)
                {
                    RatingList.RemoveAt(i);
                    break;
                }
            }

            Write();
        }
        public static int GetUserID()
        {
            bool validInput;
            int userId = 0;

            Console.WriteLine("Bitte geben Sie ihre ID ein.");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out userId);                    

            } while (!validInput && userId < 0);

            return userId;
        }

        private static bool DoesGuidExist(Guid idToCheck)
        {
            foreach(var rating in RatingList)
            {
                if (idToCheck == rating.Id)
                    return true;
            }

            return false;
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
            DateTime changedAtUtc = DateTime.Parse(properties[7]);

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

            RatingList.Add(new Rating(id, recipeId, userId, new SchoolGrade(quality), new SchoolGrade(difficulty), review, cookingTime, changedAtUtc));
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
                isValid = false;
            if (!DateTime.TryParse(properties[7], out DateTime changedAtUtc))
                isValid = false;

            return true;
        }

        public static string ToCsvLine(Rating rating)
        {
            string csvLine = $"{rating.Id};{rating.RecipeId};{rating.UserId};{rating.Quality.Value};{rating.Difficulty.Value};{rating.Review};{rating.CookingTime};{rating.ChangedAtUtc}";

            return csvLine;
        }
    }
}
