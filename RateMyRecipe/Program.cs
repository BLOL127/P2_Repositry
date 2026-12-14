namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RecipeFile.Read();

            RatingsFile.Read();
        }
    }
}
