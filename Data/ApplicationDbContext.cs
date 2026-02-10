using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LifeHacks.Models;

namespace LifeHacks.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<BaseActivity> BaseActivities { get; set; }
        public DbSet<FinanceEntry> FinanceEntries { get; set; }
        public DbSet<HealthLog> HealthLogs { get; set; }
        public DbSet<ToDoItem> ToDoItems { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<FoodPrep> FoodPreps { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<MealIngredient> MealIngredients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FinanceEntry>()
                .Property(f => f.Amount)
                .HasColumnType("decimal(18,2)");
        }
    }
}
