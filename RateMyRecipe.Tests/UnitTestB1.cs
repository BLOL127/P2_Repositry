namespace RateMyRecipe.Tests;

public class UnitTestB1
{
    //SchoolGrade Test:
    [Fact]
    public void SchoolGrade_ValidValue1_SetsValue()
    {
        SchoolGrade grade = new SchoolGrade(1);

        Assert.Equal(1, grade.Value);
    }

    [Fact]
    public void SchoolGrade_ValidValue5_SetsValue()
    {
        SchoolGrade grade = new SchoolGrade(5);

        Assert.Equal(5, grade.Value);
    }

    [Fact]
    public void SchoolGrade_InvalidValue0_ThrowsException()
    {
        bool exceptionThrown = false;

        try
        {
            SchoolGrade grade = new SchoolGrade(0);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        Assert.True(exceptionThrown);
    }

    [Fact]
    public void SchoolGrade_InvalidValue6_ThrowsException()
    {
        bool exceptionThrown = false;

        try
        {
            SchoolGrade grade = new SchoolGrade(6);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        Assert.True(exceptionThrown);
    }

    [Fact]
    public void SchoolGrade_Describe_ReturnsCorrectText()
    {
        SchoolGrade grade = new SchoolGrade(1);

        Assert.Equal("1 – Sehr gut", grade.Describe());
    }

    [Fact]
    public void SchoolGrade_ToString_ReturnsDescription()
    {
        SchoolGrade grade = new SchoolGrade(2);

        Assert.Equal("2 – Gut", grade.ToString());
    }

    //Recipe Tests

    [Fact]
    public void Recipe_Constructor_SetsAllProperties()
    {
        Recipe recipe = new Recipe(1, "Pizza", 30, 4);

        Assert.Equal(
        "Rezept: Pizza (ID: 1)\n" +
        "Zubereitungszeit: 30 Minuten\n" +
        "Portionen: 4",
        recipe.Describe());
    }

    [Fact]
    public void Recipe_Describe_RetursCorrectText()
    {
        Recipe recipe = new Recipe(1, "Pizza", 30, 4);

        Assert.Equal(
            "Rezept: Pizza (ID: 1)\n" +
            "Zubereitungszeit: 30 Minuten\n" +
            "Portionen: 4",
            recipe.Describe());
    }

    //Entity Tests

    [Fact]
    public void Entity_SetsChangedAtUtc()
    {
        Recipe recipe = new Recipe(1, "Pizza", 30, 4);

        Assert.NotEqual(default(DateTimeOffset), recipe.ChangedAtUtc);
    }

    //Rating Tests

    [Fact]
    public void Rating_Constructor_SetsAllProperties()
    {
        Rating rating = new Rating(
            1, 10,
            new SchoolGrade(1),
            new SchoolGrade(2),
            "Sehr gutes Rezept",
            30);

        Assert.Equal(1, rating.RecipeId);
        Assert.Equal(10, rating.UserId);
        Assert.Equal(1, rating.Quality.Value);
        Assert.Equal(2, rating.Difficulty.Value);
        Assert.Equal("Sehr gutes Rezept", rating.Review);
        Assert.Equal(30, rating.CookingTime);
    }

    [Fact]
    public void Rating_EmptyReview_ThrowsException()
    {
        bool exceptionThrown = false;

        try
        {
            Rating rating = new Rating(
                1, 10,
                new SchoolGrade(1),
                new SchoolGrade(2),
                "",
                30);
        }
        catch (ArgumentException)
        {
            exceptionThrown = true;
        }

        Assert.True(exceptionThrown);
    }

    [Fact]
    public void Rating_NullCookingTime_IsAllowed()
    {
        Rating rating = new Rating(
            1, 10,
            new SchoolGrade(1),
            new SchoolGrade(2),
            "Gutes Rezept",
            null);

        Assert.Null(rating.CookingTime);
    }

    [Fact]
    public void Rating_ZeroCookingTime_ThrowsException()
    {
        bool exceptionThrown = false;

        try
        {
            Rating rating = new Rating(
                1, 10,
                new SchoolGrade(1),
                new SchoolGrade(2),
                "Gutes Rezept",
                0);
        }
        catch (ArgumentException)
        {
            exceptionThrown = true;
        }

        Assert.True(exceptionThrown);
    }

    [Fact]
    public void Rating_NegativeCookingTime_ThrowsException()
    {
        bool exceptionThrown = false;

        try
        {
            Rating rating = new Rating(
                1, 10,
                new SchoolGrade(1),
                new SchoolGrade(2),
                "Gutes Rezept",
                -5);
        }
        catch (ArgumentException)
        {
            exceptionThrown = true;
        }

        Assert.True(exceptionThrown);
    }

    [Fact]
    public void Rating_Clone_CreatesCopyWithSameProperties()
    {
        Rating original = new Rating(
            1, 10,
            new SchoolGrade(1),
            new SchoolGrade(2),
            "Sehr gutes Rezept",
            30);

        Rating copy = original.Clone();

        Assert.NotSame(original, copy);
        Assert.Equal(original.RecipeId, copy.RecipeId);
        Assert.Equal(original.UserId, copy.UserId);
        Assert.Equal(original.Quality.Value, copy.Quality.Value);
        Assert.Equal(original.Difficulty.Value, copy.Difficulty.Value);
        Assert.Equal(original.Review, copy.Review);
        Assert.Equal(original.CookingTime, copy.CookingTime);
    }
}
