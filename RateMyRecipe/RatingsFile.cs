using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public class RatingsFile
    {
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ratings.txt");
        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            StreamReader sr = new StreamReader(_path);
            using (sr)
            {
                while (!sr.EndOfStream)
                {
                    Console.WriteLine($"Zeile: {sr.ReadLine()}");
                }
            }
        }

        public static void Write(List<string> list)
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            StreamWriter sw = new StreamWriter(_path);

            using (sw)
            {
                foreach (var item in list)
                {
                    sw.WriteLine(item);
                }
            }

        }
    }
}
