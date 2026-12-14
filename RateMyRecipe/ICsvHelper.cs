using System;
using System.IO;
using System.Reflection.Metadata;
namespace RateMyRecipe
{
	public interface ICsvReader
	{
        private static readonly string _path;
        public static void Read()
		{
            StreamReader sr = new StreamReader(_path);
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

        public static void Write(List<string> list)  // TODO: String in Ratings umwandeln, sobald die Klasse existiert
        {

            StreamWriter sw = new StreamWriter(_path);

            using (sw)
            {
                foreach(var item in list)
                {
                    sw.WriteLine(item);
                }
            }
            
        }

        
    }


}
