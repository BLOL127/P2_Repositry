
using System;
using Xunit;

namespace RateMyRecipe.Tests
{
    public class UnitTestB9
    {
        [Fact]
        public void WrapReview_ShortReview_RemainsUnchanged()
        {
            Rating rating = new Rating(
                1, 1,
                new SchoolGrade(1),
                new SchoolGrade(2),
                "Sehr gutes Rezept!",
                null);

            string result = rating.WrapReview();

            Assert.Equal("Sehr gutes Rezept!", result);
        }

        [Fact]
        public void WrapReview_LongReview_CreatesNewLines()
        {
            Rating rating = new Rating(
                1, 1,
                new SchoolGrade(1),
                new SchoolGrade(2),
                "Dieses Rezept ist wirklich sehr gut und einfach zuzubereiten. Ich werde es bestimmt wieder kochen.",
                null);

            string result = rating.WrapReview();

            Assert.Contains(Environment.NewLine, result);
        }

        [Fact]
        public void WrapReview_LinesDoNotExceed60Characters()
        {
            Rating rating = new Rating(
                1, 1,
                new SchoolGrade(1),
                new SchoolGrade(2),
                "Dieses Rezept ist wirklich sehr gut und einfach zuzubereiten. Ich werde es bestimmt wieder kochen.",
                null);

            string result = rating.WrapReview();
            string[] lines = result.Split(
                new[] { Environment.NewLine },
                StringSplitOptions.None);

            foreach (string line in lines)
            {
                Assert.True(line.Length <= 60);
            }
        }

        [Fact]
        public void WrapReview_DoesNotSplitWords()
        {
            Rating rating = new Rating(
                1, 1,
                new SchoolGrade(1),
                new SchoolGrade(2),
                "Dieses Rezept ist wirklich sehr gut und einfach zuzubereiten.",
                null);

            string result = rating.WrapReview();

            Assert.Contains("zuzubereiten", result);
            Assert.DoesNotContain("zuzubereite-\n", result);
        }
    }
}

