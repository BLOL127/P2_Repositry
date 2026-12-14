using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public static  class RecipleFile
    {
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "recipes.txt");

        public static void Read()
        {
            if (!File.Exists(_path))
                throw new FileNotFoundException($"{_path} was not found!");

            StreamReader sr = new StreamReader(_path);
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
