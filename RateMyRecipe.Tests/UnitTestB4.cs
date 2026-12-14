
using System;
using System.IO;
using Xunit;

namespace RateMyRecipe.Tests
{
    public class UnitTestB4
    {
        // RecipeFile Tests

        [Fact]
        public void FindById_ExistingId_ReturnsRecipe()
        {
            Recipe? recipe = RecipleFile.FindById(1);

            Assert.NotNull(recipe);
            Assert.Equal(1, recipe.RecipeId);
            Assert.Equal("Chocolate Cake", recipe.Title);
        }

        [Fact]
        public void FindById_NonExistingId_ReturnsNull()
        {
            Recipe? recipe = RecipleFile.FindById(-1);

            Assert.Null(recipe);
        }

        // RatingsFile Tests

        [Fact]
        public void RatingsFile_Read_DisplaysRatings()
        {
            StringWriter output = new StringWriter();
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetOut(output);

                RatingsFile.Read();

                string result = output.ToString();

                Assert.Contains("User-ID:", result);
                Assert.Contains("Bewertung:", result);
                Assert.Contains("Qualität:", result);
                Assert.Contains("Schwierigkeit:", result);
            }
            finally
            {
                Console.SetOut(originalOutput);
                output.Dispose();
            }
        }
    }
}

