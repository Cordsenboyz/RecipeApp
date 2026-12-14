namespace RecipeApp.Api.Models;

public class Recipe
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public int Servings { get; set; }
    public int Minutes { get; set; }
    public List<Step> Steps { get; set; } = [];
    public List<RecipeIngredient> Ingredients { get; set; } = [];
}

public class Step
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public int Position { get; set; }
    public required string Text { get; set; }
}

public class Ingredient
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public class Unit
{
    public int Id { get; set; }
    public required string Code { get; set; }
}

public class RecipeIngredient
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal? Amount { get; set; }
    public int? UnitId { get; set; }
    public Unit? Unit { get; set; }
    public int Position { get; set; }
}