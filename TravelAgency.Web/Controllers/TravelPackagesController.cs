using Microsoft.AspNetCore.Mvc;
using TravelAgency.Domain.Models;
using TravelAgency.Service.Implementations;
using TravelAgency.Service.Interfaces;

namespace TravelAgency.Web.Controllers
{
    public class TravelPackagesController : Controller
    {
        private readonly ITravelPackageService _service;
        private readonly IDestinationService _destinationService; 
      
        public TravelPackagesController(ITravelPackageService service, IDestinationService destinationService)
        {
            _service = service;
            _destinationService = destinationService;
        }

        public async Task<IActionResult> Index()
        {
            var packages = await _service.GetAllAsync();
            return View(packages);
        }

        public IActionResult Create()
            => View();

        [HttpPost]
        public async Task<IActionResult> Create(TravelPackage model)
        {
            if (!ModelState.IsValid) return View(model);

            await _service.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var package = await _service.GetByIdAsync(id);
            if (package == null) return NotFound();

            return View(package);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TravelPackage model)
        {
            if (!ModelState.IsValid) return View(model);

            await _service.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        //public async Task<IActionResult> Details(Guid id)
        //{
        //    var package = await _service.GetByIdAsync(id);
        //    if (package == null) return NotFound();

        //    return View(package);
        //}

        public async Task<IActionResult> Details(Guid id)
        {
            var package = await _service.GetByIdAsync(id);
            if (package == null) return NotFound();

           
            ViewBag.CountryInfo = await _destinationService.GetCountryInfoAsync(package.Destination);

            return View(package);
        }
    }
}
