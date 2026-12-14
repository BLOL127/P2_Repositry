using RateMyRecipe;

namespace RateMyRecipe.Tests;

public class FileTests
{
    [Fact]
    public void RecipeReadTest()
    {
        RecipeFile.recipeList.Clear();

        RecipeFile.Read();

        List<Recipe> expected = new List<Recipe>
        {
            new Recipe(1, "Chocolate Cake", 30, 8),
            new Recipe(2, "Pancakes", 15, 4),
            new Recipe(3, "Blueberry Muffins", 20, 12),
            new Recipe(4, "Banana Bread", 45, 10),
            new Recipe(5, "Caprese Salad", 0, 4),
            new Recipe(6, "Vegetable Lasagna", 45, 6),
            new Recipe(7, "Chicken Parmesan", 40, 4),
            new Recipe(8, "Beef Tacos", 20, 4),
            new Recipe(9, "Greek Salad", 15, 4),
            new Recipe(10, "Spinach and Feta Stuffed Chicken", 30, 4),
            new Recipe(11, "Pulled Pork Sandwiches", 360, 4),
            new Recipe(12, "Mushroom Risotto", 30, 4),
            new Recipe(13, "Lemon Garlic Roast Chicken", 60, 4),
            new Recipe(14, "Chocolate Chip Cookies", 20, 24),
            new Recipe(15, "Classic Margherita Pizza", 15, 4),
            new Recipe(16, "Grilled Chicken", 20, 4),
            new Recipe(17, "Spaghetti Carbonara", 20, 4),
            new Recipe(18, "Beef Stir Fry", 15, 4),
            new Recipe(19, "Vegetable Curry", 30, 4),
            new Recipe(20, "Shrimp Scampi", 15, 4),
            new Recipe(21, "Vegetable Stir-Fry", 20, 4),
            new Recipe(22, "Quinoa Salad", 25, 4),
            new Recipe(23, "Teriyaki Salmon", 15, 4),
            new Recipe(24, "Cauliflower Fried Rice", 20, 4),
            new Recipe(25, "Black Bean Tacos", 20, 4),
            new Recipe(26, "Butternut Squash Soup", 30, 4),
            new Recipe(27, "Lentil Curry", 40, 4),
            new Recipe(28, "Avocado Toast", 10, 2),
            new Recipe(29, "Caprese Sandwich", 10, 2),
            new Recipe(30, "Shakshuka", 25, 2)
        };

        Assert.Equal(expected.Count, RecipeFile.recipeList.Count);

        for (int i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i].RecipeId, RecipeFile.recipeList[i].RecipeId);
            Assert.Equal(expected[i].Title, RecipeFile.recipeList[i].Title);
            Assert.Equal(expected[i].CookingTime, RecipeFile.recipeList[i].CookingTime);
            Assert.Equal(expected[i].ServingSize, RecipeFile.recipeList[i].ServingSize);
        }
    }

    [Fact]
    public void RatingsReadTest()
    {
        RecipeFile.recipeList.Clear();
        RatingsFile.ratingList.Clear();

        RecipeFile.Read();
        RatingsFile.Read();

        List<Rating> expected = new List<Rating>
        {
            new Rating(1, 2, new SchoolGrade(1), new SchoolGrade(5), "Delicious! Best chocolate cake ever.", 35),
            new Rating(2, 2, new SchoolGrade(1), new SchoolGrade(1), "These pancakes are amazing! Fluffy and delicious.", null),
            new Rating(2, 2, new SchoolGrade(5), new SchoolGrade(3), "Disappointing pancakes. They were too dry and lacked flavor.", 12),
            new Rating(3, 3, new SchoolGrade(1), new SchoolGrade(4), "These muffins are amazing! Perfect texture and sweetness.", null),
            new Rating(4, 4, new SchoolGrade(2), new SchoolGrade(4), "Delicious banana bread recipe! Moist and flavorful.", 20),
            new Rating(5, 5, new SchoolGrade(1), new SchoolGrade(5), "Simple yet delicious salad. Love the combination of flavors.", null),
            new Rating(6, 5, new SchoolGrade(5), new SchoolGrade(4), "My kids did not like it.", 55),
            new Rating(17, 12, new SchoolGrade(2), new SchoolGrade(4), "Classic carbonara recipe! Simple and delicious.", null),
            new Rating(18, 13, new SchoolGrade(1), new SchoolGrade(2), "Amazing stir-fry! The beef is tender and flavorful.", null),
            new Rating(19, 14, new SchoolGrade(2), new SchoolGrade(3), "Delicious vegetable curry! Love the combination of spices.", null),
            new Rating(20, 15, new SchoolGrade(1), new SchoolGrade(2), "Fantastic shrimp scampi! Perfectly cooked shrimp with a delicious garlic butter sauce.", 25),
            new Rating(7, 2, new SchoolGrade(1), new SchoolGrade(1), "Fantastic chicken parmesan! The chicken is tender and the marinara sauce is flavorful.", null),
            new Rating(8, 3, new SchoolGrade(4), new SchoolGrade(2), "Disappointing beef tacos. The meat was dry and lacked flavor.", null),
            new Rating(9, 4, new SchoolGrade(1), new SchoolGrade(1), "Amazing Greek salad! Love the combination of flavors.", 40),
            new Rating(10, 5, new SchoolGrade(3), new SchoolGrade(3), "Spinach and feta stuffed chicken was okay, but a bit bland.", null),
            new Rating(11, 6, new SchoolGrade(1), new SchoolGrade(4), "Incredible pulled pork sandwiches! The pork is so tender and flavorful.", null),
            new Rating(12, 7, new SchoolGrade(4), new SchoolGrade(4), "Mushroom risotto was a letdown. It was too mushy and lacked flavor.", null),
            new Rating(13, 8, new SchoolGrade(2), new SchoolGrade(2), "Perfect lemon garlic roast chicken! The flavors are amazing.", null),
            new Rating(14, 9, new SchoolGrade(5), new SchoolGrade(4), "Chocolate chip cookies were burnt and tasted terrible.", null),
            new Rating(15, 10, new SchoolGrade(1), new SchoolGrade(4), "Fantastic classic margherita pizza! The crust is perfect and the flavors are delicious.", null)
        };

        Assert.Equal(expected.Count, RatingsFile.ratingList.Count);

        for (int i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i].RecipeId, RatingsFile.ratingList[i].RecipeId);
            Assert.Equal(expected[i].UserId, RatingsFile.ratingList[i].UserId);
            Assert.Equal(expected[i].Quality, RatingsFile.ratingList[i].Quality);
            Assert.Equal(expected[i].Difficulty, RatingsFile.ratingList[i].Difficulty);
            Assert.Equal(expected[i].Review, RatingsFile.ratingList[i].Review);
            Assert.Equal(expected[i].CookingTime, RatingsFile.ratingList[i].CookingTime);
        }
    }

    [Theory]
    [InlineData(1, 2, 1, 5, "Delicious!", 35)]
    [InlineData(2, 3, 2, 4, "Very good!", null)]
    [InlineData(3, 4, 5, 1, "Not good!", 20)]
    [InlineData(4, 5, 3, 3, "Average!", null)]
    [InlineData(5, 6, 4, 2, "Could be better!", 60)]
    public void ToCsvLineTest(
    int recipeId,
    int userId,
    int quality,
    int difficulty,
    string review,
    int? cookingTime)
    {
        Rating rating = new Rating(
            recipeId,
            userId,
            new SchoolGrade(quality),
            new SchoolGrade(difficulty),
            review,
            cookingTime
        );

        string expected = $"{rating.Id};{recipeId};{userId}; {quality}; {difficulty};{review};{cookingTime}";

        string actual = RatingsFile.ToCsvLine(rating);

        Assert.Equal(expected, actual);
    }
}