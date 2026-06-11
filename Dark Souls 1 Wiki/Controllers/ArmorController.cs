using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Controllers
{
    public class ArmorController : Controller
    {
        private readonly IArmorService _armorService;

        public ArmorController(IArmorService armorService)
        {
            _armorService = armorService;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var armors = await _armorService.SearchArmorsAsync(searchString);
            return View(armors);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var armor = await _armorService.GetArmorDetailsWithReviewsAsync(id.Value);
            if (armor == null) return NotFound();

            return View(armor);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Type,Weight,Description,Location,ImageUrl")] Armor armor)
        {
            if (ModelState.IsValid)
            {
                await _armorService.CreateArmorAsync(armor);
                return RedirectToAction(nameof(Index));
            }
            return View(armor);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var armor = await _armorService.GetArmorByIdAsync(id.Value);
            if (armor == null) return NotFound();

            return View(armor);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Type,Weight,Description,Location,ImageUrl")] Armor armor)
        {
            if (id != armor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _armorService.UpdateArmorAsync(armor);
                }
                catch (DbUpdateConcurrencyException)
                {
                    var exists = await _armorService.GetArmorByIdAsync(armor.Id) != null;
                    if (!exists) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(armor);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var armor = await _armorService.GetArmorByIdAsync(id.Value);
            if (armor == null) return NotFound();

            return View(armor);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _armorService.DeleteArmorAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}