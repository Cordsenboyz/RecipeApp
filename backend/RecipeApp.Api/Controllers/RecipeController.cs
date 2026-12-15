using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Api.Data;

namespace RecipeApp.Api.Controllers;

public record RecipeSummary(int Id, string Title, string? Description, int Servings, int Minutes);
public record RecipeStep(int Position, string Text);
public record RecipeIngredientDetail(string Name, decimal? Amount, string? Unit);
public record RecipeDetail(int Id, string Title, string? Description, int Servings, int Minutes,
    List<RecipeIngredientDetail> Ingredients, List<RecipeStep> Steps);

[ApiController]
[Route("api/recipes")]
public class RecipesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<RecipeSummary>> GetAll() =>
        await db.Recipes
            .OrderBy(r => r.Title)
            .Select(r => new RecipeSummary(r.Id, r.Title, r.Description, r.Servings, r.Minutes))
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RecipeDetail>> GetById(int id)
    {
        var recipe = await db.Recipes
            .Where(r => r.Id == id)
            .Select(r => new RecipeDetail(
                r.Id, r.Title, r.Description, r.Servings, r.Minutes,
                r.Ingredients.OrderBy(i => i.Position)
                    .Select(i => new RecipeIngredientDetail(i.Ingredient.Name, i.Amount,
                        i.Unit == null ? null : i.Unit.Code)).ToList(),
                r.Steps.OrderBy(s => s.Position)
                    .Select(s => new RecipeStep(s.Position, s.Text)).ToList()))
            .FirstOrDefaultAsync();

        if (recipe is null)
            return NotFound();

        return Ok(recipe);
    }
}
