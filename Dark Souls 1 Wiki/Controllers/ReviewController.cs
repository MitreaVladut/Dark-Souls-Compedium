using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Dark_Souls_1_Wiki.Data;
using Dark_Souls_1_Wiki.Models;
using Microsoft.AspNetCore.Authorization;

namespace Dark_Souls_1_Wiki.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reviews
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Boss)
                .Include(r => r.Weapon)
                .Include(r => r.Armor)
                .Include(r => r.Location)
                .ToListAsync();
            return View(reviews);
        }

        // GET: Reviews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews.FirstOrDefaultAsync(m => m.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // GET: Review/Create
        public IActionResult Create(int? bossId, int? weaponId, int? armorId, int? locationId)
        {
            ViewBag.BossId = bossId;
            ViewBag.WeaponId = weaponId;
            ViewBag.ArmorId = armorId;
            ViewBag.LocationId = locationId;

            return View();
        }

        // POST: Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Content,BossId,WeaponId,ArmorId,LocationId")] Review review)
        {
            review.AuthorNickname = User.Identity?.Name ?? "Anonymous Hollow";
            review.CreatedAt = DateTime.Now;

            ModelState.Remove("AuthorNickname");

            if (ModelState.IsValid)
            {
                // Save to database
                _context.Add(review);
                await _context.SaveChangesAsync();

                // Redirect back to the specific item page
                if (review.BossId != null) return RedirectToAction("Details", "Boss", new { id = review.BossId });
                if (review.WeaponId != null) return RedirectToAction("Details", "Weapon", new { id = review.WeaponId });
                if (review.ArmorId != null) return RedirectToAction("Details", "Armor", new { id = review.ArmorId });
                if (review.LocationId != null) return RedirectToAction("Details", "Locations", new { id = review.LocationId });

                return RedirectToAction("Index", "Home");
            }

            return View(review);
        }

        // GET: Reviews/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        // POST: Reviews/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AuthorNickname,Content,Rating,CreatedAt")] Review review)
        {
            if (id != review.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(review);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReviewExists(review.Id))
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
            return View(review);
        }

        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            if (review.AuthorNickname != User.Identity?.Name && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return RedirectToAction("Index", "Home");

            if (review.AuthorNickname != User.Identity?.Name && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            int? bossId = review.BossId;
            int? weaponId = review.WeaponId;
            int? armorId = review.ArmorId;
            int? locationId = review.LocationId;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            if (User.IsInRole("Admin"))
            {
                return RedirectToAction(nameof(Index));
            }

            if (bossId.HasValue) return RedirectToAction("Details", "Boss", new { id = bossId });
            if (weaponId.HasValue) return RedirectToAction("Details", "Weapon", new { id = weaponId });
            if (armorId.HasValue) return RedirectToAction("Details", "Armor", new { id = armorId });
            if (locationId.HasValue) return RedirectToAction("Details", "Locations", new { id = locationId });

            return RedirectToAction("Index", "Home");
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.Id == id);
        }
    }
}
