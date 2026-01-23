using Microsoft.AspNetCore.Mvc;
using TravelAgency.Domain.Models;
using TravelAgency.Service.Implementations;
using TravelAgency.Service.Interfaces;
using TravelAgency.Domain.DTO;

namespace TravelAgency.Web.Controllers
{
    public class TravelPackagesController : Controller
    {
        private readonly ITravelPackageService _service;
        private readonly IDestinationService _destinationService;
        private readonly IWeatherService _weatherService; 

        public TravelPackagesController(ITravelPackageService packageService, IDestinationService destinationService, IWeatherService weatherService)
        {
            _service = packageService;
            _destinationService = destinationService;
            _weatherService = weatherService;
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

        public async Task<IActionResult> Details(Guid id)
        {
            var package = await _service.GetByIdAsync(id);
            if (package == null) return NotFound();
            var countryInfo = await _destinationService.GetCountryInfoAsync(package.Destination);
            ViewBag.CountryInfo = countryInfo;
       
            string cityForWeather = countryInfo?.Capital ?? package.Destination;
            ViewBag.WeatherInfo = await _weatherService.GetWeatherAsync(cityForWeather);

            return View(package);
        }

    }
}
