using LifeHacks.Models;
using Microsoft.EntityFrameworkCore;

namespace LifeHacks.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Look for any ingredients.
            if (context.Ingredients.Any())
            {
                return;   // DB has been seeded
            }

            var ingredients = new Ingredient[]
            {
                // General
                new Ingredient { Name = "Sugar", Category = "General", Protein = 0, Carbs = 100, Fat = 0, Fiber = 0 },
                new Ingredient { Name = "Tea (Dust/Leaves)", Category = "General", Protein = 20, Carbs = 40, Fat = 0, Fiber = 0 }, // Raw values, usually negligible in drink
                new Ingredient { Name = "Coffee (Instant)", Category = "General", Protein = 10, Carbs = 70, Fat = 0, Fiber = 0 },
                new Ingredient { Name = "Water", Category = "General", Protein = 0, Carbs = 0, Fat = 0, Fiber = 0 },
                new Ingredient { Name = "Honey", Category = "General", Protein = 0.3, Carbs = 82, Fat = 0, Fiber = 0.2 },

                // Grains & Pulses
                new Ingredient { Name = "Rice (White, Cooked)", Category = "Grains", Protein = 2.7, Carbs = 28, Fat = 0.3, Fiber = 0.4 },
                new Ingredient { Name = "Rice (Brown, Cooked)", Category = "Grains", Protein = 2.6, Carbs = 23, Fat = 0.9, Fiber = 1.8 },
                new Ingredient { Name = "Quinoa (Cooked)", Category = "Grains", Protein = 4.4, Carbs = 21, Fat = 1.9, Fiber = 2.8 },
                new Ingredient { Name = "Barley (Cooked)", Category = "Grains", Protein = 2.3, Carbs = 28, Fat = 0.4, Fiber = 3.8 },
                new Ingredient { Name = "Millet (Bajra)", Category = "Grains", Protein = 11, Carbs = 67, Fat = 5, Fiber = 8 },
                new Ingredient { Name = "Wheat Flour (Whole)", Category = "Grains", Protein = 13, Carbs = 72, Fat = 2.5, Fiber = 10.7 },
                new Ingredient { Name = "Oats (Rolled)", Category = "Grains", Protein = 16.9, Carbs = 66, Fat = 6.9, Fiber = 10.6 },
                new Ingredient { Name = "Corn", Category = "Vegetables", Protein = 3.2, Carbs = 19, Fat = 1.2, Fiber = 2.7 },
                
                new Ingredient { Name = "Lentils (Cooked)", Category = "Pulses", Protein = 9, Carbs = 20, Fat = 0.4, Fiber = 7.9 },
                new Ingredient { Name = "Chickpeas (Cooked)", Category = "Pulses", Protein = 8.9, Carbs = 27, Fat = 2.6, Fiber = 7.6 },
                new Ingredient { Name = "Kidney Beans (Rajma)", Category = "Pulses", Protein = 8.7, Carbs = 22.8, Fat = 0.5, Fiber = 7.4 },
                new Ingredient { Name = "Black Beans", Category = "Pulses", Protein = 8.9, Carbs = 23, Fat = 0.5, Fiber = 8.7 },
                new Ingredient { Name = "Green Gram (Mung Bean)", Category = "Pulses", Protein = 24, Carbs = 63, Fat = 1.2, Fiber = 16 },
                new Ingredient { Name = "Toor Dal (Pigeon Peas)", Category = "Pulses", Protein = 22, Carbs = 63, Fat = 1.5, Fiber = 15 },

                // Dairy & Eggs
                new Ingredient { Name = "Milk (Whole)", Category = "Dairy", Protein = 3.2, Carbs = 4.8, Fat = 3.3, Fiber = 0 },
                new Ingredient { Name = "Milk (Skim)", Category = "Dairy", Protein = 3.4, Carbs = 5, Fat = 0.1, Fiber = 0 },
                new Ingredient { Name = "Yogurt (Plain)", Category = "Dairy", Protein = 3.5, Carbs = 4.7, Fat = 3.3, Fiber = 0 },
                new Ingredient { Name = "Greek Yogurt", Category = "Dairy", Protein = 10, Carbs = 3.6, Fat = 0.4, Fiber = 0 },
                new Ingredient { Name = "Egg (Whole)", Category = "Proteins", Protein = 13, Carbs = 1.1, Fat = 11, Fiber = 0 },
                new Ingredient { Name = "Egg White", Category = "Proteins", Protein = 11, Carbs = 0.7, Fat = 0.2, Fiber = 0 },
                new Ingredient { Name = "Paneer (Cottage Cheese)", Category = "Dairy", Protein = 18, Carbs = 1.2, Fat = 20, Fiber = 0 },
                new Ingredient { Name = "Butter", Category = "Dairy", Protein = 0.9, Carbs = 0.1, Fat = 81, Fiber = 0 },
                new Ingredient { Name = "Cheese (Cheddar)", Category = "Dairy", Protein = 25, Carbs = 1.3, Fat = 33, Fiber = 0 },
                new Ingredient { Name = "Cream (Heavy)", Category = "Dairy", Protein = 2, Carbs = 3, Fat = 36, Fiber = 0 },

                // Proteins (Meat)
                new Ingredient { Name = "Chicken Breast", Category = "Proteins", Protein = 31, Carbs = 0, Fat = 3.6, Fiber = 0 },
                new Ingredient { Name = "Chicken Thigh", Category = "Proteins", Protein = 24, Carbs = 0, Fat = 8, Fiber = 0 },
                new Ingredient { Name = "Chicken Wings", Category = "Proteins", Protein = 18, Carbs = 0, Fat = 16, Fiber = 0 },
                new Ingredient { Name = "Beef (Minced)", Category = "Proteins", Protein = 26, Carbs = 0, Fat = 17, Fiber = 0 },
                new Ingredient { Name = "Beef Steak", Category = "Proteins", Protein = 25, Carbs = 0, Fat = 19, Fiber = 0 },
                new Ingredient { Name = "Mutton/Lamb", Category = "Proteins", Protein = 25, Carbs = 0, Fat = 21, Fiber = 0 },
                new Ingredient { Name = "Pork Chop", Category = "Proteins", Protein = 24, Carbs = 0, Fat = 13, Fiber = 0 },
                new Ingredient { Name = "Fish (Salmon)", Category = "Proteins", Protein = 20, Carbs = 0, Fat = 13, Fiber = 0 },
                new Ingredient { Name = "Fish (Tuna, Canned)", Category = "Proteins", Protein = 26, Carbs = 0, Fat = 1, Fiber = 0 },
                new Ingredient { Name = "Shrimp", Category = "Proteins", Protein = 24, Carbs = 0.2, Fat = 0.3, Fiber = 0 },

                // Vegetables
                new Ingredient { Name = "Potato", Category = "Vegetables", Protein = 2, Carbs = 17, Fat = 0.1, Fiber = 2.2 },
                new Ingredient { Name = "Onion", Category = "Vegetables", Protein = 1.1, Carbs = 9, Fat = 0.1, Fiber = 1.7 },
                new Ingredient { Name = "Tomato", Category = "Vegetables", Protein = 0.9, Carbs = 3.9, Fat = 0.2, Fiber = 1.2 },
                new Ingredient { Name = "Spinach", Category = "Vegetables", Protein = 2.9, Carbs = 3.6, Fat = 0.4, Fiber = 2.2 },
                new Ingredient { Name = "Cauliflower", Category = "Vegetables", Protein = 1.9, Carbs = 5, Fat = 0.3, Fiber = 2 },
                new Ingredient { Name = "Broccoli", Category = "Vegetables", Protein = 2.8, Carbs = 7, Fat = 0.4, Fiber = 2.6 },
                new Ingredient { Name = "Carrot", Category = "Vegetables", Protein = 0.9, Carbs = 10, Fat = 0.2, Fiber = 2.8 },
                new Ingredient { Name = "Cucumber", Category = "Vegetables", Protein = 0.7, Carbs = 3.6, Fat = 0.1, Fiber = 0.5 },
                new Ingredient { Name = "Bell Pepper (Capsicum)", Category = "Vegetables", Protein = 1, Carbs = 6, Fat = 0.2, Fiber = 2.1 },
                new Ingredient { Name = "Cabbage", Category = "Vegetables", Protein = 1.3, Carbs = 5.8, Fat = 0.1, Fiber = 2.5 },
                new Ingredient { Name = "Okra (Lady Finger)", Category = "Vegetables", Protein = 1.9, Carbs = 7, Fat = 0.2, Fiber = 3.2 },
                new Ingredient { Name = "Eggplant (Brinjal)", Category = "Vegetables", Protein = 1, Carbs = 6, Fat = 0.2, Fiber = 3 },
                new Ingredient { Name = "Green Peas", Category = "Vegetables", Protein = 5, Carbs = 14, Fat = 0.4, Fiber = 5 },

                // Fruits
                new Ingredient { Name = "Apple", Category = "Fruits", Protein = 0.3, Carbs = 14, Fat = 0.2, Fiber = 2.4 },
                new Ingredient { Name = "Banana", Category = "Fruits", Protein = 1.1, Carbs = 23, Fat = 0.3, Fiber = 2.6 },
                new Ingredient { Name = "Orange", Category = "Fruits", Protein = 0.9, Carbs = 12, Fat = 0.1, Fiber = 2.4 },
                new Ingredient { Name = "Grapes", Category = "Fruits", Protein = 0.7, Carbs = 18, Fat = 0.2, Fiber = 0.9 },
                new Ingredient { Name = "Mango", Category = "Fruits", Protein = 0.8, Carbs = 15, Fat = 0.4, Fiber = 1.6 },
                new Ingredient { Name = "Pineapple", Category = "Fruits", Protein = 0.5, Carbs = 13, Fat = 0.1, Fiber = 1.4 },
                new Ingredient { Name = "Papaya", Category = "Fruits", Protein = 0.5, Carbs = 11, Fat = 0.3, Fiber = 1.7 },
                new Ingredient { Name = "Watermelon", Category = "Fruits", Protein = 0.6, Carbs = 8, Fat = 0.2, Fiber = 0.4 },
                new Ingredient { Name = "Strawberry", Category = "Fruits", Protein = 0.7, Carbs = 8, Fat = 0.3, Fiber = 2 },

                // Fats & Oils
                new Ingredient { Name = "Oil (Vegetable/Sunflower)", Category = "Fats & Oils", Protein = 0, Carbs = 0, Fat = 100, Fiber = 0 },
                new Ingredient { Name = "Olive Oil", Category = "Fats & Oils", Protein = 0, Carbs = 0, Fat = 100, Fiber = 0 },
                new Ingredient { Name = "Coconut Oil", Category = "Fats & Oils", Protein = 0, Carbs = 0, Fat = 100, Fiber = 0 },
                new Ingredient { Name = "Mustard Oil", Category = "Fats & Oils", Protein = 0, Carbs = 0, Fat = 100, Fiber = 0 },
                new Ingredient { Name = "Ghee", Category = "Fats & Oils", Protein = 0, Carbs = 0, Fat = 100, Fiber = 0 },

                // Spices & Herbs
                new Ingredient { Name = "Coriander (Powder)", Category = "Spices", Protein = 12, Carbs = 55, Fat = 18, Fiber = 42 },
                new Ingredient { Name = "Cumin (Seeds)", Category = "Spices", Protein = 18, Carbs = 44, Fat = 22, Fiber = 10 },
                new Ingredient { Name = "Turmeric (Powder)", Category = "Spices", Protein = 8, Carbs = 65, Fat = 10, Fiber = 21 },
                new Ingredient { Name = "Ginger (Fresh)", Category = "Spices", Protein = 1.8, Carbs = 18, Fat = 0.8, Fiber = 2 },
                new Ingredient { Name = "Garlic", Category = "Spices", Protein = 6.4, Carbs = 33, Fat = 0.5, Fiber = 2.1 },
                new Ingredient { Name = "Chili Powder", Category = "Spices", Protein = 12, Carbs = 50, Fat = 14, Fiber = 35 },
                new Ingredient { Name = "Black Pepper", Category = "Spices", Protein = 10, Carbs = 64, Fat = 3, Fiber = 25 },
                new Ingredient { Name = "Salt", Category = "Spices", Protein = 0, Carbs = 0, Fat = 0, Fiber = 0 },
                new Ingredient { Name = "Clove", Category = "Spices", Protein = 6, Carbs = 65, Fat = 13, Fiber = 34 },
                new Ingredient { Name = "Cardamom", Category = "Spices", Protein = 11, Carbs = 68, Fat = 7, Fiber = 28 }
            };

            context.Ingredients.AddRange(ingredients);
            context.SaveChanges();
        }
    }
}
