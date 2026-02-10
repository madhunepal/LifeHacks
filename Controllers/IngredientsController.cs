using LifeHacks.Data;
using LifeHacks.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LifeHacks.Controllers
{
    [Authorize]
    public class IngredientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IngredientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ingredients
        public async Task<IActionResult> Index()
        {
            return View(await _context.Ingredients.ToListAsync());
        }

        // GET: Ingredients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ingredients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Category,Protein,Carbs,Fat,Fiber,Vitamins,Minerals")] Ingredient ingredient)
        {
            if (ModelState.IsValid)
            {
                // Basic check for duplicates
                if (await _context.Ingredients.AnyAsync(i => i.Name == ingredient.Name))
                {
                    ModelState.AddModelError("Name", "Ingredient already exists.");
                    return View(ingredient);
                }

                _context.Add(ingredient);
                await _context.SaveChangesAsync();
                
                // Allow return url for modal usage
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest") 
                {
                    return Json(new { success = true, ingredient = ingredient });
                }

                return RedirectToAction(nameof(Index));
            }
             if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                 return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }
            return View(ingredient);
        }
        
        // API: Ingredients/Search?term=abc
        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            var ingredients = await _context.Ingredients
                .Where(i => i.Name.ToLower().Contains(term.ToLower()) || i.Category.ToLower().Contains(term.ToLower()))
                .Select(i => new { label = i.Name, category = i.Category, value = i.Id, protein = i.Protein, carbs = i.Carbs, fat = i.Fat, fiber = i.Fiber })
                .ToListAsync();
            return Json(ingredients);
        }

        // API: Ingredients/GetByCategory?category=Grains
        [HttpGet]
        public async Task<IActionResult> GetByCategory(string category)
        {
             var ingredients = await _context.Ingredients
                .Where(i => i.Category == category)
                .OrderBy(i => i.Name)
                .Select(i => new { value = i.Id, text = i.Name })
                .ToListAsync();
            return Json(ingredients);
        }
    }
}
