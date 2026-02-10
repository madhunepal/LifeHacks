using LifeHacks.Data;
using LifeHacks.Models;
using LifeHacks.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LifeHacks.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Calculate Total Money Spent (Expense type)
            var totalMoneySpent = await _context.FinanceEntries
                .Where(f => f.UserId == userId && f.Type == FinanceType.Expense)
                .SumAsync(f => f.Amount);

            // Count Pending Tasks
            var pendingTasksCount = await _context.ToDoItems
                .CountAsync(t => t.UserId == userId && !t.IsCompleted);

            // Get Today's Health Log
            var today = DateTime.UtcNow.Date;
            var todayHealth = await _context.HealthLogs
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.CreatedDate)
                .FirstOrDefaultAsync(h => h.CreatedDate.Date == today);

            // Recent Finance
            var recentFinance = await _context.FinanceEntries
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedDate)
                .Take(5)
                .ToListAsync();

            // Recent Food Prep
            var recentFoodPrep = await _context.FoodPreps
                .Include(f => f.MealIngredients)
                .ThenInclude(mi => mi.Ingredient)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedDate)
                .Take(5)
                .ToListAsync();

            // Recent ToDo (Pending first)
            var recentToDo = await _context.ToDoItems
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.IsCompleted)
                .ThenBy(t => t.Deadline)
                .Take(5)
                .ToListAsync();
            
            // Recent Health
             var recentHealth = await _context.HealthLogs
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.CreatedDate)
                .Take(5)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalMoneySpent = totalMoneySpent,
                PendingTasksCount = pendingTasksCount,
                TodayHealth = todayHealth,
                RecentFinance = recentFinance,
                RecentFoodPrep = recentFoodPrep,
                RecentToDo = recentToDo,
                RecentHealth = recentHealth
            };

            return View(viewModel);
        }
    }
}
