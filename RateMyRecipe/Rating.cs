using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace RateMyRecipe
{
    public class Rating : Entity
    {
        public int RecipeId { get; private set; }
        public int UserId { get; private set; }
        public SchoolGrade Quality { get; private set; }
        public SchoolGrade Difficulty { get; private set; }
        public string Review { get; private set; }
        public int? CookingTime { get; private set; }

        public Rating(int recipeId, int userId, SchoolGrade quality, SchoolGrade difficulty, string review, int? cookingTime) : base()
        {
            if (string.IsNullOrWhiteSpace(review))
            {
                throw new ArgumentException("Review darf nicht leer sein.");
            }

            if (cookingTime.HasValue && cookingTime.Value <= 0)
            {
                throw new ArgumentException(
                    "CookingTime muss größer als 0 sein.");
            }

            RecipeId = recipeId;
            UserId = userId;
            Quality = quality;
            Difficulty = difficulty;
            Review = review;
            CookingTime = cookingTime;
        }

        public Rating(Guid id, int recipeId, int userId, SchoolGrade quality, SchoolGrade difficulty, string review, int? cookingTime, DateTime changedAtUtc) : base(id, changedAtUtc)
        {
            if (string.IsNullOrWhiteSpace(review))
            {
                throw new ArgumentException("Review darf nicht leer sein.");
            }

            if (cookingTime.HasValue && cookingTime.Value <= 0)
            {
                throw new ArgumentException(
                    "CookingTime muss größer als 0 sein.");
            }

            RecipeId = recipeId;
            UserId = userId;
            Quality = quality;
            Difficulty = difficulty;
            Review = review;
            CookingTime = cookingTime;
        }

        public override string Describe()
        {
            string format = "";

            format =    $"User ID: {UserId}\nRezept ID: {RecipeId}\n" +
                        $"Qualität: {Quality}\nSchwierigkeit: {Difficulty}" +
                        $"Kommentar: {WrapReview()}\n" +
                        $"{ConvertTimeToAgoText(this.ChangedAtUtc)}\n";

            return format;
        }

        public string WrapReview()
        {
            string[] words = Review.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            StringBuilder result = new StringBuilder();

            return WrapWords(words, 0, "", result);
        }

        public string ConvertTimeToAgoText(DateTime utcTime)
        {
            DateTime normalizedUtc = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
            TimeSpan diff = DateTime.UtcNow - normalizedUtc;

            if (diff.TotalSeconds < 0)
                return "in der Zukunft";

            if (diff.TotalSeconds < 60)
                return FormatAgo(diff.TotalSeconds, "Sekunde", "Sekunden");

            if (diff.TotalMinutes < 60)
                return FormatAgo(diff.TotalMinutes, "Minute", "Minuten");

            if (diff.TotalHours < 24)
                return FormatAgo(diff.TotalHours, "Stunde", "Stunden");

            if (diff.TotalDays < 7)
                return FormatAgo(diff.TotalDays, "Tag", "Tagen");

            if (diff.TotalDays < 30)
                return FormatAgo(diff.TotalDays / 7, "Woche", "Wochen");

            if (diff.TotalDays < 365)
                return FormatAgo(diff.TotalDays / 30, "Monat", "Monaten");

            return FormatAgo(diff.TotalDays / 365, "Jahr", "Jahren");
        }

        public Rating Clone()
        {
            return new Rating(Id ,RecipeId, UserId, Quality, Difficulty, Review, CookingTime, ChangedAtUtc);
        }

        private static string WrapWords(string[] words, int index, string currentLine, StringBuilder result)
        {
            if (index >= words.Length)
            {
                if (currentLine.Length > 0)
                {
                    if (result.Length > 0)
                        result.AppendLine();

                    result.Append(currentLine);
                }

                return result.ToString();
            }

            string word = words[index];

            if (currentLine.Length == 0)
            {
                if (word.Length > 60)
                {
                    if (result.Length > 0)
                        result.AppendLine();

                    result.Append(word);
                    return WrapWords(words, index + 1, "", result);
                }

                return WrapWords(words, index + 1, word, result);
            }

            if (currentLine.Length + 1 + word.Length <= 60)
            {
                return WrapWords(words, index + 1, currentLine + " " + word, result);
            }

            if (result.Length > 0)
                result.AppendLine();

            result.Append(currentLine);

            return WrapWords(words, index, "", result);
        }

        private static DateTime ConverToViennaTime(DateTime timeToConvert)
        {
            DateTime convertedTime;

            TimeZoneInfo targetTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Vienna");

            convertedTime = TimeZoneInfo.ConvertTimeFromUtc(timeToConvert, targetTimeZone);

            return convertedTime;
        }

        private static string FormatAgo(double rawValue, string singular, string plural)
        {
            int value = (int)rawValue;
            string unit = value == 1 ? singular : plural;

            return $"vor {value} {unit}";
        }
    }
}