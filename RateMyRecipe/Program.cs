namespace RateMyRecipe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CsvReader reader = new CsvReader("recipe");
            reader.Read();
        }
    }
}
