using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Api.Data;

namespace RecipeApp.Api.Controllers;

public record RecipeSummary(int Id, string Title, string? Description, int Servings, int Minutes);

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
}