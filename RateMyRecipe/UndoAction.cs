
namespace RateMyRecipe
{
    public class UndoAction : IMenuAction
    {
        public int Number => 3;
        public string Description => "Letzte Aktion rückgängig machen";

        public void Execute(int userId)
        {
            RecipeFile.UndoLastChange();
            RatingsFile.UndoLastChange(userId);
        }
    }
}
