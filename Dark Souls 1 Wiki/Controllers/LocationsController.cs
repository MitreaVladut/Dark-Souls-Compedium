using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Controllers
{
    public class LocationsController : Controller
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var locations = await _locationService.SearchLocationsAsync(searchString);
            return View(locations);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var location = await _locationService.GetLocationDetailsWithReviewsAsync(id.Value);
            if (location == null) return NotFound();

            return View(location);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,ImageUrl,KeyFeatures,ConnectedTo")] Location location)
        {
            if (ModelState.IsValid)
            {
                await _locationService.CreateLocationAsync(location);
                return RedirectToAction(nameof(Index));
            }
            return View(location);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var location = await _locationService.GetLocationByIdAsync(id.Value);
            if (location == null) return NotFound();

            return View(location);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,ImageUrl,KeyFeatures,ConnectedTo")] Location location)
        {
            if (id != location.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _locationService.UpdateLocationAsync(location);
                }
                catch (DbUpdateConcurrencyException)
                {
                    var exists = await _locationService.GetLocationByIdAsync(location.Id) != null;
                    if (!exists) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(location);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var location = await _locationService.GetLocationByIdAsync(id.Value);
            if (location == null) return NotFound();

            return View(location);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _locationService.DeleteLocationAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}