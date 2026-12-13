using System;
using System.IO;
using System.Reflection.Metadata;
namespace RateMyRecipe
{
	public static class CsvReader
	{
		public static void ReadRecipes()
		{
			string path = Path.Combine(AppContext.BaseDirectory, ".." , "..", "..", "recipes.txt");

            StreamReader sr = new StreamReader(path);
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

        public static void ReadRating()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ratings.txt");

            StreamReader sr = new StreamReader(path);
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
    }


}
