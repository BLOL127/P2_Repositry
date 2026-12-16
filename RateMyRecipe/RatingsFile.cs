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

        public static int UserID { get; private set; } = 0;

        public static List<Rating> RatingList = new List<Rating>();
        private static UndoStack<Rating> _undoStack = new UndoStack<Rating>();
        private static Stack<string> _undoOrder = new Stack<string>();
        private const int MaxHistory = 5;
        private static Queue<string> _history = new Queue<string>();
        private static int _amountOfRatings = 0;
        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            RecipeFile.Read();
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

        public static void ListAllRatingsWithId()
        {
            int idToSearchFor;
            bool validInput;
            Console.Write("Bitte geben Sie die ID des Rezeptes ein, von dem Sie die Bewertungen sehen wollen: ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out idToSearchFor);

                if (!validInput || !RecipeFile.ContainsId(idToSearchFor))
                {
                    Console.WriteLine("Ein Rezept mit dieser ID existiert nicht.");
                    return;
                }

            } while (!validInput || idToSearchFor < 0);


            Read();

            foreach (var rating in RatingList)
            {
                if(rating.RecipeId == idToSearchFor)
                    Console.WriteLine($"{rating.Describe()}");
            }
        }

        public static void ListAllRatings()
        {
            Read();

            foreach(var rating in RatingList)
            {
                Console.WriteLine($"{rating.Describe()}");
            }
        }

        public static void ListOwnRatings(int userId)
        {
            RecipeFile.Read();
            Read();

            foreach (var rating in RatingList)
            {
                if (rating.UserId == userId)
                    Console.WriteLine($"{rating.Describe()}");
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

            if(_amountOfRatings >= 3)
            {
                Console.WriteLine("Sie können nicht mehr als 3 Bewertungen machen.");
                return;
            }

            Console.Write("Bitte geben Sie die ID des Rezepts ein, welches Sie bewerten wollen: ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out recipteId);

                if (!validInput || !RecipeFile.ContainsId(recipteId))
                {
                    Console.WriteLine("Ein Rezept mit dieser ID existiert nicht.");
                    return;
                }

            } while (!validInput || recipteId < 0);

            Console.Write("Bitte geben Sie die Qualität des Rezepts ein (1 - Sehr Gut, 5 - Nicht Genügend): ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out quality);

                if (!validInput)
                    Console.WriteLine("Ungültige Qualitätsnote");

                if (!(quality > 0 && quality < 6))
                    validInput = false;

            } while (!validInput);

            Console.Write("Bitte geben Sie die Schwierigkeit des Rezepts ein (1 - Sehr Gut, 5 - Nicht Genügend): ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out difficulty);

                if (!validInput)
                    Console.WriteLine("Ungültige Schwierigkeitsnote");

                if (!(difficulty > 0 && difficulty < 6))
                    validInput = false;

            } while (!validInput);

            Console.Write("Bitte geben Sie einen Kommentar ein: ");
            do
            {
                review = Console.ReadLine()!.Trim();

                if (string.IsNullOrWhiteSpace(review))
                    Console.WriteLine("Bitte geben Sie etwas ein.");

            } while (string.IsNullOrWhiteSpace(review));

            Console.Write("Bitte geben Sie Ihre Kochzeit (in Minuten) ein: ");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out ownCookingTime);

                if (!validInput)
                    Console.WriteLine("Ungültige Kochzeit");

            } while (!validInput || ownCookingTime <= 0);

            Rating newRating = new Rating(recipteId, userdId, new SchoolGrade(quality), new SchoolGrade(difficulty), review, ownCookingTime);

            RatingList.Add(newRating);
            _undoStack.Push(newRating.Clone());
            _undoOrder.Push("RatingAdded");
            AddHistory($"Bewertung für Rezept {recipteId} hinzugefügt.");
            _amountOfRatings++;

            Write();
        }

        public static void DeleteRating(int userId)
        {
            Console.Write("Bitte geben Sie die Kommentar ID ein: ");
            string userInput = Console.ReadLine()!.Trim();

            if (!Guid.TryParse(userInput, out Guid deletionGuid))
            {
                Console.WriteLine("Ungültige Kommentar ID.");
                return;
            }

            for (int i = 0; i < RatingList.Count; i++)
            {
                if (RatingList[i].Id == deletionGuid &&
                    RatingList[i].UserId == userId)
                {
                    _undoStack.Push(RatingList[i].Clone());
                    _undoOrder.Push("RatingDeleted");


                    AddHistory($"Bewertung für Rezept {RatingList[i].RecipeId} gelöscht.");

                    RatingList.RemoveAt(i);
                    Write();

                    Console.WriteLine("Bewertung gelöscht.");
                    if(_amountOfRatings > 0)
                        _amountOfRatings--;

                    return;
                }
            }

            Console.WriteLine("Bewertung nicht gefunden.");
        }

        public static void EditRating(int userId)
        {
            string userInput;
            bool validInput;
            int newQuality = 0;
            int newDifficulty = 0;
            string newReview = "";
            int newOwnCookingTime = 0;

            Console.Write("Bitte geben Sie die Kommentar ID ein: ");
            userInput = Console.ReadLine()!.Trim();

            if (!Guid.TryParse(userInput, out Guid editGuid))
            {
                Console.WriteLine("Ungültige Kommentar ID.");
                return;
            }

            if (!ContainsGuid(editGuid))
                return;

            Console.WriteLine("Bei leerer Eingabe bleibt der alte Wert beibehalten.");

            Thread.Sleep(500);

            Console.Write("Bitte geben Sie die neue Qualität des Rezepts ein (1 - Sehr Gut, 5 - Nicht Genügend): ");
            do
            {
                userInput = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(userInput))
                    break;

                validInput = int.TryParse(userInput, out newQuality);

                if (!validInput)
                    Console.WriteLine("Ungültige Note");

                if (!(newQuality > 0 && newQuality < 6))
                    validInput = false;

            } while (!validInput);

            Console.Write("Bitte geben Sie die neue Schwierigkeit des Rezepts ein (1 - Sehr Gut, 5 - Nicht Genügend): ");
            do
            {
                userInput = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(userInput))
                    break;

                validInput = int.TryParse(userInput, out newDifficulty);

                if (!validInput)
                    Console.WriteLine("Ungültige Note");

                if (!(newDifficulty > 0 && newDifficulty < 6))
                    validInput = false;

            } while (!validInput);

            Console.Write("Bitte geben Sie den neuen Kommentar ein: ");
            userInput = Console.ReadLine()!;

            if (!string.IsNullOrWhiteSpace(userInput))
                newReview = userInput;

            Console.Write("Bitte geben Sie Ihre neue Kochzeit (in Minuten) ein: ");
            do
            {
                userInput = Console.ReadLine()!;

                validInput = int.TryParse(userInput, out newOwnCookingTime);

                if (string.IsNullOrWhiteSpace(userInput))
                    break;

                if (!validInput)
                    Console.WriteLine("Errormeldung...");

            } while (!validInput || newOwnCookingTime <= 0);



            for (int i = 0; i < RatingList.Count; i++)
            {
                if (editGuid == RatingList[i].Id)
                {
                    // Alten Zustand speichern
                    _undoStack.Push(RatingList[i].Clone());
                    _undoOrder.Push("RatingEdited");

                    if (newQuality != 0)
                        RatingList[i].Quality = new SchoolGrade(newQuality);

                    if (newDifficulty != 0)
                        RatingList[i].Difficulty = new SchoolGrade(newDifficulty);

                    if (!string.IsNullOrWhiteSpace(newReview))
                        RatingList[i].Review = newReview;

                    if (newOwnCookingTime != 0)
                        RatingList[i].CookingTime = newOwnCookingTime;

                    RatingList[i].ChangedAtUtc = DateTime.UtcNow;

                    AddHistory($"Bewertung für Rezept {RatingList[i].RecipeId} bearbeitet.");

                    break;
                }
            }

            Write();
        }

        public static void RegisterRecipeEdit()
        {
            _undoOrder.Push("RecipeEdited");
            AddHistory("Rezept bearbeitet.");
        }

        public static int GetUserID()
        {
            bool validInput;
            int userId = 0;

            Console.WriteLine("Bitte geben Sie ihre ID ein.");
            do
            {
                validInput = int.TryParse(Console.ReadLine()!, out userId);

            } while (!validInput || userId < 0);

            return userId;
        }

        public static void SortByQuality()
        {
            Read();

            for (int i = 0; i < RatingList.Count - 1; i++)
            {
                int tempBestIndex = i;

                for (int j = i + 1; j < RatingList.Count; j++)
                {
                    if (RatingList[j].Quality.Value < RatingList[tempBestIndex].Quality.Value)
                        tempBestIndex = j;
                }

                if (i != tempBestIndex)
                {
                    Rating a = RatingList[i];
                    Rating b = RatingList[tempBestIndex];

                    Swap<Rating>(ref a, ref b);

                    RatingList[i] = a;
                    RatingList[tempBestIndex] = b;
                }
            }

            Write();
        }

        public static void SortByNewest()
        {
            Read();

            for (int i = 0; i < RatingList.Count - 1; i++)
            {
                int tempBestIndex = i;

                for (int j = i + 1; j < RatingList.Count; j++)
                {
                    if (RatingList[j].ChangedAtUtc > RatingList[tempBestIndex].ChangedAtUtc)
                        tempBestIndex = j;
                }

                if (i != tempBestIndex)
                {
                    Rating a = RatingList[i];
                    Rating b = RatingList[tempBestIndex];

                    Swap<Rating>(ref a, ref b);

                    RatingList[i] = a;
                    RatingList[tempBestIndex] = b;
                }
            }

            Write();
        }

        public static string ToCsvLine(Rating rating)
        {
            string csvLine = $"{rating.Id};{rating.RecipeId};{rating.UserId};{rating.Quality.Value};{rating.Difficulty.Value};{rating.Review};{rating.CookingTime};{rating.ChangedAtUtc}";

            return csvLine;
        }

        public static void UndoLastChange(int userId)
        {
            if (_undoOrder.Count == 0)
            {
                Console.WriteLine("Keine Aktion zum Rückgängigmachen vorhanden.");
                return;
            }

            string lastAction = _undoOrder.Pop();

            if (lastAction == "RecipeEdited")
            {
                RecipeFile.UndoLastRecipeEdit();
                AddHistory("Rezeptänderung rückgängig gemacht.");
                return;
            }

            if (lastAction == "RecipeAdded")
            {
                RecipeFile.UndoLastRecipeAdd();
                AddHistory("Hinzufügen des Rezepts rückgängig gemacht.");
                return;
            }

            if (!_undoStack.TryPop(out Rating previousRating))
            {
                Console.WriteLine("Kein Rating zum Rückgängigmachen vorhanden.");
                return;
            }

            if (lastAction == "RatingAdded")
            {
                for (int i = 0; i < RatingList.Count; i++)
                {
                    if (RatingList[i].Id == previousRating.Id)
                    {
                        RatingList.RemoveAt(i);
                        Write();

                        AddHistory($"Hinzufügen der Bewertung für Rezept {previousRating.RecipeId} rückgängig gemacht.");
                        Console.WriteLine("Hinzufügen rückgängig gemacht.");
                        return;
                    }
                }
            }
            else if (lastAction == "RatingDeleted")
            {
                RatingList.Add(previousRating);
                Write();

                AddHistory($"Löschen der Bewertung für Rezept {previousRating.RecipeId} rückgängig gemacht.");
                Console.WriteLine("Löschen rückgängig gemacht.");
            }
            else if (lastAction == "RatingEdited")
            {
                for (int i = 0; i < RatingList.Count; i++)
                {
                    if (RatingList[i].Id == previousRating.Id)
                    {
                        RatingList[i] = previousRating;
                        Write();

                        AddHistory($"Bearbeiten der Bewertung für Rezept {previousRating.RecipeId} rückgängig gemacht.");
                        Console.WriteLine("Bearbeiten rückgängig gemacht.");
                        return;
                    }
                }

                RatingList.Add(previousRating);
                Write();

                AddHistory($"Löschen der Bewertung für Rezept {previousRating.RecipeId} rückgängig gemacht.");

                Console.WriteLine("Löschen rückgängig gemacht.");
            }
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

            string leftPad = new string(' ', 13);

            Console.WriteLine($"{leftPad}     Schwierigkeit (1-5)");
            Console.WriteLine($"{leftPad}╔═════╦═════╦═════╦═════╦═════╗");
            Console.Write($"{leftPad}║");

            for (int difficulty = 1; difficulty <= 5; difficulty++)
            {
                Console.Write($"  {difficulty}  ║");
            }

            Console.WriteLine();

            Console.WriteLine("         ╔═══╬═════╬═════╬═════╬═════╬═════╣");

            for (int quality = 0; quality < 5; quality++)
            {
                string leftLabel = quality switch
                {
                    1 => "Qualität ",
                    2 => "(1 - 5)  ",
                    _ => "         "
                };

                Console.Write($"{leftLabel}║ {quality + 1} ║");

                for (int difficulty = 0; difficulty < 5; difficulty++)
                {
                    Console.Write($" {statistics[quality, difficulty],2}  │");
                }
                Console.WriteLine();

                if (quality < 4)
                {
                    Console.WriteLine("         ╠═══╬─────┼─────┼─────┼─────┼─────┤");
                }
                else
                {
                    Console.WriteLine("         ╚═══╩─────┴─────┴─────┴─────┴─────┘");
                }
            }
        }

        public static void ShowHistory()
        {
            Console.WriteLine("===== Verlauf =====");

            if (_history.Count == 0)
            {
                Console.WriteLine("Noch keine Aktionen vorhanden.");
                return;
            }

            foreach (string action in _history)
            {
                Console.WriteLine(action);
            }
        }
        public static void RegisterRecipeAdd(int recipeId)
        {
            _undoOrder.Push("RecipeAdded");
            AddHistory($"Rezept {recipeId} hinzugefügt.");
        }

        private static void AddHistory(string action)
        {
            _history.Enqueue(action);

            if (_history.Count > MaxHistory)
            {
                _history.Dequeue();
            }
        }

        private static bool DoesGuidExist(Guid idToCheck)
        {
            foreach (var rating in RatingList)
            {
                if (idToCheck == rating.Id)
                    return true;
            }

            return false;
        }

        private static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        private static bool CanConvertRating(string stringToConvert)
        {
            string[] properties = stringToConvert.Split(";");

            if (properties.Length != 8)
                return false;

            if (!CheckIfValid(properties))
                return false;

            Guid id = Guid.Parse(properties[0]);
            int recipeId = int.Parse(properties[1]);
            int userId = int.Parse(properties[2]);
            int quality = int.Parse(properties[3]);
            int difficulty = int.Parse(properties[4]);
            string review = properties[5];
            int? cookingTime = null;
            DateTime changedAtUtc = DateTime.Parse(properties[7]);

            if (!RecipeFile.ContainsId(recipeId))
                return false;

            if (int.TryParse(properties[6], out int time))
                cookingTime = time;

            review = properties[5];

            RatingList.Add(new Rating(id, recipeId, userId, new SchoolGrade(quality), new SchoolGrade(difficulty), review, cookingTime, changedAtUtc));
            return true;
        }

        private static bool ContainsGuid(Guid guidToCheck)
        {
            foreach (var rating in RatingList)
            {
                if (rating.Id == guidToCheck)
                    return true;
            }

            return false;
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
            if (!DateTime.TryParse(properties[7], out DateTime changedAtUtc))
                isValid = false;

            return isValid;
        }

    }
}
