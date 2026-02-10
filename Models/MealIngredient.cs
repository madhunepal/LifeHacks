using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeHacks.Models
{
    public class MealIngredient
    {
        public int Id { get; set; }

        public int FoodPrepId { get; set; }
        public FoodPrep? FoodPrep { get; set; }

        public int IngredientId { get; set; }
        public Ingredient? Ingredient { get; set; }

        [Range(0, 5000)]
        public double Quantity { get; set; } // in grams

        [NotMapped]
        public double Protein => Ingredient != null ? (Ingredient.Protein * Quantity / 100) : 0;

        [NotMapped]
        public double Carbs => Ingredient != null ? (Ingredient.Carbs * Quantity / 100) : 0;

        [NotMapped]
        public double Fat => Ingredient != null ? (Ingredient.Fat * Quantity / 100) : 0;
        
        [NotMapped]
        public double Fiber => Ingredient != null ? (Ingredient.Fiber * Quantity / 100) : 0;

        [NotMapped]
        public double Calories => Ingredient != null ? (Ingredient.Calories * Quantity / 100) : 0;
    }
}
