using System.ComponentModel.DataAnnotations;

namespace LifeHacks.Models
{
    public class Ingredient
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ingredient Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public string Category { get; set; } = "General";

        // Nutritional properties per 100g
        [Range(0, 1000)]
        public double Protein { get; set; } // per 100g

        [Range(0, 1000)]
        public double Carbs { get; set; } // per 100g

        [Range(0, 1000)]
        public double Fat { get; set; } // per 100g

        [Range(0, 1000)]
        public double Fiber { get; set; } // per 100g

        public string Vitamins { get; set; } = string.Empty;

        public string Minerals { get; set; } = string.Empty;

        public double Calories => (Protein * 4) + (Carbs * 4) + (Fat * 9);
    }
}
