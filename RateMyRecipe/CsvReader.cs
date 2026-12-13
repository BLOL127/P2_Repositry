using System;
using System.IO;
using System.Reflection.Metadata;
namespace RateMyRecipe
{
	public static class CsvReader
	{
        private static readonly string RecipePath = Path.Combine(AppContext.BaseDirectory, ".." , "..", "..", "recipes.txt");
        private static readonly string RatingsPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ratings.txt");
        public static void ReadRecipes()
		{

            StreamReader sr = new StreamReader(RecipePath);
			int counter = 0;
            using (sr)
			{
				while(!sr.EndOfStream)
				{
					counter++;
                    Console.WriteLine($"{counter}. Zeile: {sr.ReadLine()}");
				}
			}
		}

        public static void ReadRatings()
        {
            StreamReader sr = new StreamReader(RatingsPath);
            int counter = 0;
            using (sr)
            {
                while (!sr.EndOfStream)
                {
                    counter++;
                    Console.WriteLine($"{counter}. Zeile: {sr.ReadLine()}");
                }
            }

        }

        public static void WriteRatings(List<string> ratingList)  // TODO: String in Ratings umwandeln, sobald die Klasse existiert
        {

            StreamWriter sw = new StreamWriter(RatingsPath);

            using (sw)
            {
                foreach(var rating in ratingList)
                {
                    sw.WriteLine(rating);
                }
            }
            
        }
    }


}
