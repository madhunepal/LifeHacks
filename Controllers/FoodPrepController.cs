using System.Security.Claims;
using LifeHacks.Data;
using LifeHacks.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LifeHacks.Controllers
{
    [Authorize]
    public class FoodPrepController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FoodPrepController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FoodPrep
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var foodPreps = await _context.FoodPreps
                .Include(f => f.MealIngredients)
                .ThenInclude(mi => mi.Ingredient)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedDate)
                .ToListAsync();
            return View(foodPreps);
        }

        // GET: FoodPrep/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FoodPrep/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MealName,MealIngredients")] FoodPrep foodPrep)
        {
            // Validate ingredients - Ensure user selected from list
            if (foodPrep.MealIngredients != null)
            {
                var invalidIngredients = foodPrep.MealIngredients.Where(mi => mi.IngredientId == 0).ToList();
                if(invalidIngredients.Any())
                {
                     // Convert to binding error or generic error
                     ModelState.AddModelError("", "One or more ingredients were not selected from the list. Please select a valid ingredient.");
                }
            }

            // UserId and CreatedDate are set by controller, so remove from validation
            ModelState.Remove("UserId");
            ModelState.Remove("CreatedDate");

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                foodPrep.UserId = userId;
                foodPrep.CreatedDate = DateTime.UtcNow;

                _context.Add(foodPrep);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(foodPrep);
        }

        // GET: FoodPrep/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var foodPrep = await _context.FoodPreps
                .Include(f => f.MealIngredients)
                .ThenInclude(mi => mi.Ingredient)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (foodPrep == null)
            {
                return NotFound();
            }
            return View(foodPrep);
        }

        // POST: FoodPrep/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MealName,MealIngredients,CreatedDate,UserId")] FoodPrep foodPrep)
        {
            if (id != foodPrep.Id)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (foodPrep.UserId != userId)
            {
                 return Unauthorized();
            }
            
            // Validate ingredients
             if (foodPrep.MealIngredients != null && foodPrep.MealIngredients.Any(mi => mi.IngredientId == 0))
            {
               ModelState.AddModelError("", "One or more ingredients were not selected from the list. Please select a valid ingredient.");
            }

            // CreatedDate is not modified here but might cause validation issues if not bound correctly or if we want to preserve it
            // UserId is already bound but let's be safe
            ModelState.Remove("CreatedDate");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                try
                {
                    // Fetch existing to handle relation updates correctly
                    var existingFoodPrep = await _context.FoodPreps
                        .Include(f => f.MealIngredients)
                        .FirstOrDefaultAsync(f => f.Id == id);
                        
                    if(existingFoodPrep == null) return NotFound();

                    existingFoodPrep.MealName = foodPrep.MealName;

                    // Update ingredients
                    // Remove deleted
                    if (existingFoodPrep.MealIngredients != null)
                    {
                        var newIds = foodPrep.MealIngredients?.Select(mi => mi.Id).ToList() ?? new List<int>();
                        var toRemove = existingFoodPrep.MealIngredients.Where(mi => !newIds.Contains(mi.Id)).ToList();
                        foreach(var item in toRemove) {
                            _context.MealIngredients.Remove(item);
                        }
                    }

                    // Add or Update
                    if (foodPrep.MealIngredients != null)
                    {
                        if (existingFoodPrep.MealIngredients == null) existingFoodPrep.MealIngredients = new List<MealIngredient>();

                        foreach(var item in foodPrep.MealIngredients) {
                            if(item.Id == 0) {
                                // New
                                existingFoodPrep.MealIngredients.Add(item);
                            } else {
                                // Update
                                var existingItem = existingFoodPrep.MealIngredients.FirstOrDefault(mi => mi.Id == item.Id);
                                if(existingItem != null) {
                                    existingItem.IngredientId = item.IngredientId;
                                    existingItem.Quantity = item.Quantity;
                                }
                            }
                        }
                    }

                    _context.Update(existingFoodPrep);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FoodPrepExists(foodPrep.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(foodPrep);
        }

        // GET: FoodPrep/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var foodPrep = await _context.FoodPreps
                .Include(f => f.MealIngredients)
                .ThenInclude(mi => mi.Ingredient)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (foodPrep == null)
            {
                return NotFound();
            }

            return View(foodPrep);
        }

        // POST: FoodPrep/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var foodPrep = await _context.FoodPreps.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
            
            if (foodPrep != null)
            {
                _context.FoodPreps.Remove(foodPrep);
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool FoodPrepExists(int id)
        {
            return _context.FoodPreps.Any(e => e.Id == id);
        }
    }
}
