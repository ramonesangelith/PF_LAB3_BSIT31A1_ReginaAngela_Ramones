using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RamonesAutoMobs.Data;
using RamonesAutoMobs.Models;
using System.Linq;
using System.Threading.Tasks;
namespace GreedIsland.Controllers
{
    public class CardsController : Controller
    {
        private readonly GreedDbContext _context;
        public CardsController(GreedDbContext context)
        {
            _context = context;
        }
        // GET: Cards
        public async Task<IActionResult> Index()
        {
            var cards = await _context.Cards.Where(c => !
            c.IsDeleted).ToListAsync();
            return View(cards);
        }

        // GET: Cards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var card = await _context.Cards.FirstOrDefaultAsync(m => m.Id == id
            && !m.IsDeleted);
            if (card == null) return NotFound();
            return View(card);
        }

        // GET: Cards/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cards/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult>
        Create([Bind("Name,Rarity,CharacterImageUrl,AlternateImages,Description,Power,CardType")]
Card card)
        {
            if (ModelState.IsValid)
            {
                _context.Add(card);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var card = await _context.Cards.FindAsync(id);
            if (card == null || card.IsDeleted) return NotFound();
            return View(card);
        }

        // POST: Cards/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id,
        [Bind("Id,Name,Rarity,CharacterImageUrl,AlternateImages,Description,Power,CardType,IsDeleted")]
Card card)
        {
            if (id != card.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    card.UpdatedAt = System.DateTime.UtcNow;
                    _context.Update(card);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Cards.Any(e => e.Id == card.Id))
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
            return View(card);
        }

        // GET: Cards/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var card = await _context.Cards.FirstOrDefaultAsync(m => m.Id == id
            && !m.IsDeleted);
            if (card == null) return NotFound();
            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card != null)
            {
                // soft delete for safety — change to hard delete if you prefer
                card.IsDeleted = true;
                card.UpdatedAt = System.DateTime.UtcNow;
                _context.Update(card);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CardExists(int id)
        {
            return _context.Cards.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}