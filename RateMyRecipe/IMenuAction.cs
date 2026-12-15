
namespace RateMyRecipe
{
    public interface IMenuAction
    {
        int Number { get; }
        string Description { get; }
        void Execute(int userId);
    }
}
