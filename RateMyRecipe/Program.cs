namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RecipleFile.Read();

            RatingsFile.Read();
            RatingsFile.test();
        }
    }
}
