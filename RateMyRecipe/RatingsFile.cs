
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace RateMyRecipe
{
    public class RatingsFile
    {
        private static readonly string _path =
            Path.Combine(AppContext.BaseDirectory, "ratings.txt");

        private static readonly string _csvFormat =
            "id;recipe_id;user_id;quality;difficulty;review;own_cooking_time;changed_at_utc";

        public static int UserID { get; private set; } = 0;

        public static List<Rating> RatingList = new List<Rating>();

        private static UndoStack<Rating> _ratingUndoStack =
            new UndoStack<Rating>();

        private static Stack<string> _undoActions = new Stack<string>();

        private const int MaxHistory = 5;
        private static Queue<string> _history = new Queue<string>();

        private static int _amountOfRatings = 0;

        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            RatingList.Clear();

            using (StreamReader sr = new StreamReader(_path))
            {
                sr.ReadLine();

                int counter = 0;

                while (!sr.EndOfStream)
                {
                    counter++;
                    string line = sr.ReadLine()!;

                    if (!CanConvertRating(line))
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

                foreach (Rating rating in RatingList)
                    sw.WriteLine(ToCsvLine(rating));
            }
        }

        public static void ListAllRatings()
        {
            Read();

            foreach (Rating rating in RatingList)
                Console.WriteLine(rating.Describe());
        }

        public static void ListOwnRatings(int userId)
        {
            Read();

            foreach (Rating rating in RatingList)
            {
                if (rating.UserId == userId)
                    Console.WriteLine(rating.Describe());
            }
        }

        public static void ListAllRatingsWithId()
        {
            Console.Write("Bitte geben Sie die Rezept-ID ein: ");

            if (!int.TryParse(Console.ReadLine(), out int recipeId))
            {
                Console.WriteLine("Ungültige ID.");
                return;
            }

            Read();

            foreach (Rating rating in RatingList)
            {
                if (rating.RecipeId == recipeId)
                    Console.WriteLine(rating.Describe());
            }
        }

        public static void AddRating(int userId)
        {
            Read();

            if (_amountOfRatings >= 3)
            {
                Console.WriteLine("Sie können nicht mehr als 3 Bewertungen machen.");
                return;
            }

            Console.Write("Bitte geben Sie die Rezept-ID ein: ");

            if (!int.TryParse(Console.ReadLine(), out int recipeId) ||
                recipeId <= 0)
            {
                Console.WriteLine("Ungültige Rezept-ID.");
                return;
            }

            Console.Write("Qualität (1-5): ");

            if (!int.TryParse(Console.ReadLine(), out int quality) ||
                quality < 1 || quality > 5)
            {
                Console.WriteLine("Ungültige Qualitätsnote.");
                return;
            }

            Console.Write("Schwierigkeit (1-5): ");

            if (!int.TryParse(Console.ReadLine(), out int difficulty) ||
                difficulty < 1 || difficulty > 5)
            {
                Console.WriteLine("Ungültige Schwierigkeitsnote.");
                return;
            }

            Console.Write("Kommentar: ");
            string review = Console.ReadLine()!.Trim();

            if (string.IsNullOrWhiteSpace(review))
            {
                Console.WriteLine("Bitte geben Sie einen Kommentar ein.");
                return;
            }

            Console.Write("Kochzeit in Minuten: ");

            if (!int.TryParse(Console.ReadLine(), out int cookingTime) ||
                cookingTime <= 0)
            {
                Console.WriteLine("Ungültige Kochzeit.");
                return;
            }

            Rating newRating = new Rating(
                recipeId,
                userId,
                new SchoolGrade(quality),
                new SchoolGrade(difficulty),
                review,
                cookingTime);

            RatingList.Add(newRating);

            _ratingUndoStack.Push(newRating.Clone());
            _undoActions.Push("Added");

            AddHistory($"Bewertung für Rezept {recipeId} hinzugefügt.");

            Write();
        }

        public static void DeleteRating(int userId)
        {
            Read();

            Console.Write("Bitte geben Sie die Kommentar-ID ein: ");
            string input = Console.ReadLine()!.Trim();

            if (!Guid.TryParse(input, out Guid deletionGuid))
            {
                Console.WriteLine("Ungültige Kommentar-ID.");
                return;
            }

            for (int i = 0; i < RatingList.Count; i++)
            {
                if (RatingList[i].Id == deletionGuid &&
                    RatingList[i].UserId == userId)
                {
                    Rating deletedRating = RatingList[i].Clone();

                    _ratingUndoStack.Push(deletedRating);
                    _undoActions.Push("Deleted");

                    AddHistory($"Bewertung für Rezept {deletedRating.RecipeId} gelöscht.");

                    RatingList.RemoveAt(i);
                    Write();

                    Console.WriteLine("Bewertung gelöscht.");
                    if (_amountOfRatings > 0)
                        _amountOfRatings--;

                    return;
                }
            }

            Console.WriteLine("Bewertung nicht gefunden.");
        }

        public static void EditRating(int userId)
        {
            Read();

            Console.Write("Bitte geben Sie die Kommentar-ID ein: ");
            string input = Console.ReadLine()!.Trim();

            if (!Guid.TryParse(input, out Guid editGuid))
            {
                Console.WriteLine("Ungültige Kommentar-ID.");
                return;
            }

            int index = -1;

            for (int i = 0; i < RatingList.Count; i++)
            {
                if (RatingList[i].Id == editGuid &&
                    RatingList[i].UserId == userId)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Bewertung nicht gefunden.");
                return;
            }

            Rating rating = RatingList[index];

            Console.WriteLine("Bei leerer Eingabe bleibt der alte Wert erhalten.");

            Console.Write("Neue Qualität (1-5): ");
            string qualityInput = Console.ReadLine()!;
            int newQuality = 0;

            if (!string.IsNullOrWhiteSpace(qualityInput))
            {
                if (!int.TryParse(qualityInput, out newQuality) ||
                    newQuality < 1 || newQuality > 5)
                {
                    Console.WriteLine("Ungültige Qualitätsnote.");
                    return;
                }
            }

            Console.Write("Neue Schwierigkeit (1-5): ");
            string difficultyInput = Console.ReadLine()!;
            int newDifficulty = 0;

            if (!string.IsNullOrWhiteSpace(difficultyInput))
            {
                if (!int.TryParse(difficultyInput, out newDifficulty) ||
                    newDifficulty < 1 || newDifficulty > 5)
                {
                    Console.WriteLine("Ungültige Schwierigkeitsnote.");
                    return;
                }
            }

            Console.Write("Neuer Kommentar: ");
            string newReview = Console.ReadLine()!;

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

            bool changed = newQuality != 0 ||
                           newDifficulty != 0 ||
                           !string.IsNullOrWhiteSpace(newReview) ||
                           newCookingTime != 0;

            if (!changed)
            {
                Console.WriteLine("Es wurden keine Änderungen vorgenommen.");
                return;
            }

            _ratingUndoStack.Push(rating.Clone());
            _undoActions.Push("Edited");

            if (newQuality != 0)
                rating.Quality = new SchoolGrade(newQuality);

            if (newDifficulty != 0)
                rating.Difficulty = new SchoolGrade(newDifficulty);

            if (!string.IsNullOrWhiteSpace(newReview))
                rating.Review = newReview;

            if (newCookingTime != 0)
                rating.CookingTime = newCookingTime;

            rating.ChangedAtUtc = DateTime.UtcNow;

            AddHistory($"Bewertung für Rezept {rating.RecipeId} bearbeitet.");

            Write();
        }

        public static void UndoLastChange(int userId)
        {
            if (!_undoActions.TryPop(out string action))
            {
                Console.WriteLine("Keine Ratingaktion zum Rückgängigmachen vorhanden.");
                return;
            }

            if (!_ratingUndoStack.TryPop(out Rating previousRating))
            {
                Console.WriteLine("Kein Rating-Snapshot vorhanden.");
                return;
            }

            if (action == "Added")
            {
                for (int i = 0; i < RatingList.Count; i++)
                {
                    if (RatingList[i].Id == previousRating.Id &&
                        previousRating.UserId == userId)
                    {
                        RatingList.RemoveAt(i);
                        Write();

                        AddHistory("Hinzufügen einer Bewertung rückgängig gemacht.");
                        Console.WriteLine("Hinzufügen rückgängig gemacht.");
                        return;
                    }
                }
            }
            else if (action == "Deleted")
            {
                if (previousRating.UserId == userId)
                {
                    RatingList.Add(previousRating);
                    Write();

                    AddHistory("Löschen einer Bewertung rückgängig gemacht.");
                    Console.WriteLine("Löschen rückgängig gemacht.");
                }
            }
            else if (action == "Edited")
            {
                for (int i = 0; i < RatingList.Count; i++)
                {
                    if (RatingList[i].Id == previousRating.Id &&
                        previousRating.UserId == userId)
                    {
                        RatingList[i] = previousRating;
                        Write();

                        AddHistory("Bearbeiten einer Bewertung rückgängig gemacht.");
                        Console.WriteLine("Bearbeiten rückgängig gemacht.");
                        return;
                    }
                }

                Console.WriteLine("Die Bewertung wurde nicht gefunden.");
            }
        }

        public static int GetUserID()
        {
            bool validInput;
            int userId = 0;

            Console.WriteLine("Bitte geben Sie Ihre ID ein.");

            do
            {
                validInput = int.TryParse(Console.ReadLine(), out userId);

            } while (!validInput || userId < 0);

            return userId;
        }

        public static void SortByQuality()
        {
            Read();

            for (int i = 0; i < RatingList.Count - 1; i++)
            {
                int bestIndex = i;

                for (int j = i + 1; j < RatingList.Count; j++)
                {
                    if (RatingList[j].Quality.Value <
                        RatingList[bestIndex].Quality.Value)
                        bestIndex = j;
                }

                if (i != bestIndex)
                {
                    Rating temp = RatingList[i];
                    RatingList[i] = RatingList[bestIndex];
                    RatingList[bestIndex] = temp;
                }
            }

            Write();
        }

        public static void SortByNewest()
        {
            Read();

            for (int i = 0; i < RatingList.Count - 1; i++)
            {
                int bestIndex = i;

                for (int j = i + 1; j < RatingList.Count; j++)
                {
                    if (RatingList[j].ChangedAtUtc >
                        RatingList[bestIndex].ChangedAtUtc)
                        bestIndex = j;
                }

                if (i != bestIndex)
                {
                    Rating temp = RatingList[i];
                    RatingList[i] = RatingList[bestIndex];
                    RatingList[bestIndex] = temp;
                }
            }

            Write();
        }

        public static string ToCsvLine(Rating rating)
        {
            return $"{rating.Id};{rating.RecipeId};{rating.UserId};" +
                   $"{rating.Quality.Value};{rating.Difficulty.Value};" +
                   $"{rating.Review};{rating.CookingTime};{rating.ChangedAtUtc}";
        }

        public static void ShowStatistics()
        {
            Read();

            int[,] statistics = new int[5, 5];

            foreach (Rating rating in RatingList)
            {
                int quality = rating.Quality.Value - 1;
                int difficulty = rating.Difficulty.Value - 1;

                statistics[quality, difficulty]++;
            }

            Console.WriteLine();
            Console.WriteLine("===== Statistik aller Bewertungen =====");
            Console.WriteLine("Zellenwerte = Anzahl Bewertungen für (Qualität, Schwierigkeit)");
            Console.WriteLine();

            Console.Write("             Schwierigkeit  ");

            for (int i = 1; i <= 5; i++)
                Console.Write($"{i,5}");

            Console.WriteLine();
            Console.WriteLine("             --------------------------------");

            for (int quality = 0; quality < 5; quality++)
            {
                Console.Write($"Qualität {quality + 1}  ");

                for (int difficulty = 0; difficulty < 5; difficulty++)
                    Console.Write($"{statistics[quality, difficulty],5}");

                Console.WriteLine();
            }
        }

        public static void ShowHistory()
        {
            Console.WriteLine("===== Ratingverlauf =====");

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

        private static bool CanConvertRating(string line)
        {
            string[] properties = line.Split(';');

            if (properties.Length != 8)
                return false;

            if (!Guid.TryParse(properties[0], out Guid id))
                return false;

            if (!int.TryParse(properties[1], out int recipeId))
                return false;

            if (!int.TryParse(properties[2], out int userId))
                return false;

            if (!int.TryParse(properties[3], out int quality) ||
                quality < 1 || quality > 5)
                return false;

            if (!int.TryParse(properties[4], out int difficulty) ||
                difficulty < 1 || difficulty > 5)
                return false;

            if (string.IsNullOrWhiteSpace(properties[5]))
                return false;

            int? cookingTime = null;

            if (int.TryParse(properties[6], out int time))
                cookingTime = time;

            if (!DateTime.TryParse(properties[7], out DateTime changedAtUtc))
                return false;

            RatingList.Add(new Rating(
                id,
                recipeId,
                userId,
                new SchoolGrade(quality),
                new SchoolGrade(difficulty),
                properties[5],
                cookingTime,
                changedAtUtc));

            return true;
        }
    }
}