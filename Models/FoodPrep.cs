using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeHacks.Models
{
    public class FoodPrep : BaseActivity
    {
        [Required]
        [Display(Name = "Meal Name")]
        public string MealName { get; set; } = string.Empty;

        public List<MealIngredient> MealIngredients { get; set; } = new List<MealIngredient>();

        [NotMapped]
        public double Protein => MealIngredients?.Sum(i => i.Quantity * (i.Ingredient?.Protein ?? 0) / 100) ?? 0;

        [NotMapped]
        public double Carbs => MealIngredients?.Sum(i => i.Quantity * (i.Ingredient?.Carbs ?? 0) / 100) ?? 0;

        [NotMapped]
        public double Fat => MealIngredients?.Sum(i => i.Quantity * (i.Ingredient?.Fat ?? 0) / 100) ?? 0;

        [NotMapped]
        public double Fiber => MealIngredients?.Sum(i => i.Quantity * (i.Ingredient?.Fiber ?? 0) / 100) ?? 0;

        [NotMapped]
        public double Calories => (Protein * 4) + (Carbs * 4) + (Fat * 9);
        
        [NotMapped]
        public string IngredientsSummary => MealIngredients != null 
            ? string.Join(", ", MealIngredients.Select(mi => $"{mi.Ingredient?.Name} ({mi.Quantity}g)")) 
            : string.Empty;
    }
}
