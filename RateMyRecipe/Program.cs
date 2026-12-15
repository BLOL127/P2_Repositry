namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int userId = RatingsFile.GetUserID();

            if (userId == 0)
                return;

            RecipeFile.Read();
            RatingsFile.Read();

            Menu menu = new Menu(userId);
            menu.Run();
        }
    }
}