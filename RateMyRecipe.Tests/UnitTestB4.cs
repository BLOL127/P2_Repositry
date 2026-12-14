
using System;
using System.IO;
using Xunit;

namespace RateMyRecipe.Tests
{
    public class UnitTestB4
    {
        [Fact]
        public void ContainsId_ExistingId_ReturnsTrue()
        {
            RecipeFile.Read();

            bool result = RecipeFile.ContainsId(1);

            Assert.True(result);
        }

        [Fact]
        public void ContainsId_NonExistingId_ReturnsFalse()
        {
            RecipeFile.Read();

            bool result = RecipeFile.ContainsId(-1);

            Assert.False(result);
        }

        [Fact]
        public void ListAllRecipes_DisplaysRecipes()
        {
            RecipeFile.Read();

            StringWriter output = new StringWriter();
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetOut(output);

                RecipeFile.ListAllRecipes();

                string result = output.ToString();

                Assert.Contains("Chocolate Cake", result);
                Assert.Contains("Pancakes", result);
            }
            finally
            {
                Console.SetOut(originalOutput);
                output.Dispose();
            }
        }

        [Fact]
        public void RatingsFile_Read_LoadsRatings()
        {
            RecipeFile.Read();

            RatingsFile.Read();

            Assert.NotEmpty(RatingsFile.ratingList);
        }
    }
}
