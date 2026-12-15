namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int userId = RatingsFile.GetUserID();
            if (userId <= 0)
                throw new ArgumentException("Die ID kann nicht kleiner als 1 sein.");

            RecipeFile.Read();
            RatingsFile.Read();

            Menu menu = new Menu(userId);
            menu.Run();
        }
    }
}