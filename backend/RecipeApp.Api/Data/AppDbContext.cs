using Microsoft.EntityFrameworkCore;
using RecipeApp.Api.Models;

namespace RecipeApp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Unit> Units => Set<Unit>();
}