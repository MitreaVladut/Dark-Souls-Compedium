using Dark_Souls_1_Wiki.Data;
using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Controllers
{
    public class WeaponController : Controller
    {
        private readonly IWeaponService _weaponService;
        private readonly ApplicationDbContext _context; 

        public WeaponController(IWeaponService weaponService, ApplicationDbContext context)
        {
            _weaponService = weaponService;
            _context = context;
        }

        // GET: Weapon search
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var weapons = await _weaponService.SearchWeaponsAsync(searchString);
            return View(weapons);
        }

        // GET: Weapon/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var weapon = await _weaponService.GetWeaponDetailsWithReviewsAsync(id.Value);
            if (weapon == null) return NotFound();

            return View(weapon);
        }

        // GET: Weapon/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Weapon/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Type,Damage,Description,ImageUrl,CategoryId")] Weapon weapon)
        {
            if (ModelState.IsValid)
            {
                await _weaponService.CreateWeaponAsync(weapon);
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", weapon.CategoryId);
            return View(weapon);
        }

        // GET: Weapon/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var weapon = await _weaponService.GetWeaponByIdAsync(id.Value);
            if (weapon == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", weapon.CategoryId);
            return View(weapon);
        }

        // POST: Weapon/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Type,Damage,Description,ImageUrl,CategoryId")] Weapon weapon)
        {
            if (id != weapon.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _weaponService.UpdateWeaponAsync(weapon);
                }
                catch (DbUpdateConcurrencyException)
                {
                    var exists = await _weaponService.GetWeaponByIdAsync(weapon.Id) != null;
                    if (!exists) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", weapon.CategoryId);
            return View(weapon);
        }

        // GET: Weapon/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var weapon = await _weaponService.GetWeaponDetailsWithReviewsAsync(id.Value);
            if (weapon == null) return NotFound();

            return View(weapon);
        }

        // POST: Weapon/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _weaponService.DeleteWeaponAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}