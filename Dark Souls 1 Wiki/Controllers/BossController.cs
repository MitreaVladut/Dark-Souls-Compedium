using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Controllers
{
    public class BossController : Controller
    {
        private readonly IBossService _bossService;

        public BossController(IBossService bossService)
        {
            _bossService = bossService;
        }

        // GET: Boss
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var bosses = await _bossService.SearchBossesAsync(searchString);
            return View(bosses);
        }

        // GET: Boss/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var boss = await _bossService.GetBossDetailsWithReviewsAsync(id.Value);

            if (boss == null) return NotFound();

            return View(boss);
        }

        // GET: Boss/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Boss/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Location,Description,ImageUrl")] Boss boss)
        {
            if (ModelState.IsValid)
            {
                await _bossService.CreateBossAsync(boss);
                return RedirectToAction(nameof(Index));
            }
            return View(boss);
        }

        // GET: Boss/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var boss = await _bossService.GetBossByIdAsync(id.Value);
            if (boss == null) return NotFound();

            return View(boss);
        }

        // POST: Boss/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Location,Description,ImageUrl")] Boss boss)
        {
            if (id != boss.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _bossService.UpdateBossAsync(boss);
                }
                catch (DbUpdateConcurrencyException)
                {
                    var exists = await _bossService.GetBossByIdAsync(boss.Id) != null;
                    if (!exists) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(boss);
        }

        // GET: Boss/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var boss = await _bossService.GetBossByIdAsync(id.Value);
            if (boss == null) return NotFound();

            return View(boss);
        }

        // POST: Boss/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bossService.DeleteBossAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}