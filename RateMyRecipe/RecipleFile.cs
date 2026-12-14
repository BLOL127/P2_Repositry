using System;
using System.Collections.Generic;
using System.Text;

namespace RateMyRecipe
{
    public class RecipleFile : ICsvReader
    {
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "recipes.txt");
    }
}
