using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TravelAgency.Domain.Models;
using TravelAgency.Service.Interfaces;

namespace TravelAgency.Web.Controllers
{
    public class ItinerariesController : Controller
    {
        private readonly IItineraryService _itineraryService;
        private readonly ITravelPackageService _packageService;

        public ItinerariesController(IItineraryService itineraryService, ITravelPackageService packageService)
        {
            _itineraryService = itineraryService;
            _packageService = packageService;
        }

        // GET: Itineraries
        public async Task<IActionResult> Index()
        {
            var itineraries = await _itineraryService.GetAllAsync();
            return View(itineraries);
        }

        // GET: Itineraries/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var itinerary = await _itineraryService.GetByIdAsync(id);
            if (itinerary == null) return NotFound();
            return View(itinerary);
        }

        // GET: Itineraries/Create
        public async Task<IActionResult> Create()
        {
            var packages = await _packageService.GetAllAsync();
            ViewBag.TravelPackageId = new SelectList(packages, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Itinerary itinerary)
        {
            if (ModelState.IsValid)
            {
                await _itineraryService.CreateAsync(itinerary);
                return RedirectToAction(nameof(Index));
            }

            var packages = await _packageService.GetAllAsync();
            ViewBag.TravelPackageId = new SelectList(packages, "Id", "Name", itinerary.TravelPackageId);
            return View(itinerary);
        }

        // GET: Itineraries/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var itinerary = await _itineraryService.GetByIdAsync(id);
            if (itinerary == null) return NotFound();

            var packages = await _packageService.GetAllAsync();
            ViewBag.TravelPackageId = new SelectList(packages, "Id", "Name", itinerary.TravelPackageId);
            return View(itinerary);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Itinerary itinerary)
        {
            if (ModelState.IsValid)
            {
                await _itineraryService.UpdateAsync(itinerary);
                return RedirectToAction(nameof(Index));
            }
            return View(itinerary);
        }

        // GET: Itineraries/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var itinerary = await _itineraryService.GetByIdAsync(id);
            if (itinerary == null) return NotFound();
            return View(itinerary);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _itineraryService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}