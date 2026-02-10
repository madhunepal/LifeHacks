using LifeHacks.Data;
using LifeHacks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LifeHacks.Controllers
{
    [Authorize]
    public class FinanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FinanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Finance
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return View(await _context.FinanceEntries
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedDate)
                .ToListAsync());
        }

        // GET: Finance/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Finance/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Amount,Type,Category,Description,Id")] FinanceEntry financeEntry)
        {
            // UserId and CreatedDate are set by controller
            ModelState.Remove("UserId");
            ModelState.Remove("CreatedDate");

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                financeEntry.UserId = userId;
                financeEntry.CreatedDate = DateTime.UtcNow;
                _context.Add(financeEntry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(financeEntry);
        }

        // GET: Finance/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var financeEntry = await _context.FinanceEntries.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
            if (financeEntry == null)
            {
                return NotFound();
            }
            return View(financeEntry);
        }

        // POST: Finance/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Amount,Type,Category,Description,Id,CreatedDate,UserId")] FinanceEntry financeEntry)
        {
            if (id != financeEntry.Id)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (financeEntry.UserId != userId)
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(financeEntry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FinanceEntryExists(financeEntry.Id))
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
            return View(financeEntry);
        }

        private bool FinanceEntryExists(int id)
        {
            return _context.FinanceEntries.Any(e => e.Id == id);
        }
    }
}
