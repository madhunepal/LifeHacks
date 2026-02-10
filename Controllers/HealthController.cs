using LifeHacks.Data;
using LifeHacks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LifeHacks.Controllers
{
    [Authorize]
    public class HealthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HealthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Health
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return View(await _context.HealthLogs
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.CreatedDate)
                .ToListAsync());
        }

        // GET: Health/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Health/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Weight,WaterIntake,SleepHours,Mood,Id")] HealthLog healthLog)
        {
            // UserId and CreatedDate are set by controller
            ModelState.Remove("UserId");
            ModelState.Remove("CreatedDate");

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                healthLog.UserId = userId;
                healthLog.CreatedDate = DateTime.UtcNow;
                _context.Add(healthLog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(healthLog);
        }

        // GET: Health/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var healthLog = await _context.HealthLogs.FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId);
            if (healthLog == null)
            {
                return NotFound();
            }
            return View(healthLog);
        }

        // POST: Health/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Weight,WaterIntake,SleepHours,Mood,Id,CreatedDate,UserId")] HealthLog healthLog)
        {
            if (id != healthLog.Id)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (healthLog.UserId != userId)
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(healthLog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HealthLogExists(healthLog.Id))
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
            return View(healthLog);
        }

        private bool HealthLogExists(int id)
        {
            return _context.HealthLogs.Any(e => e.Id == id);
        }
    }
}
