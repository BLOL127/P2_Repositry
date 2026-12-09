using System;
using System.IO;
using System.Reflection.Metadata;
namespace RateMyRecipe
{
	public class CsvReader
	{
		private string _path;
		public string Path
		{
			get => _path;
			private set
			{
				if (string.IsNullOrEmpty(value))
					throw new ArgumentException("Der Pfad kann nicht leer sein!");
				else
					_path = value;
			}
		}
		public CsvReader(string txtName)
		{
			switch (txtName)
			{
				case "recipe":
					Path = $"C:\\Users\\BLOL\\source\\repos\\BLOL127\\P2_Repositry\\RateMyRecipe\\recipes.txt";
					break;

			}
        }

		public void Read()
		{
			StreamReader sr = new StreamReader(Path);
			int counter = 0;

			using (sr)
			{
				while(sr.Peek() >= 0)
				{
					counter++;
                    Console.WriteLine($"{counter}. Zeile");
				}
			}
		}
	}
}
