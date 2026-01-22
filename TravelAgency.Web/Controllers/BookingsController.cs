using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TravelAgency.Domain.Models;
using TravelAgency.Repository.Interfaces;
using TravelAgency.Service.Interfaces;

namespace TravelAgency.Web.Controllers
{
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly ICustomerService _customerService; 
        private readonly ITravelPackageService _packageService;
        public BookingsController(IBookingService bookingService,
                                  ICustomerService customerService,
                                  ITravelPackageService packageService)
        {
            _bookingService = bookingService;
            _customerService = customerService;
            _packageService = packageService;
        }

        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingService.GetAllAsync();
            return View(bookings);
        }

        public async Task<IActionResult> Create()
        {
          
            var customers = await _customerService.GetAllAsync();
            var packages = await _packageService.GetAllAsync();

            ViewBag.CustomerId = new SelectList(customers, "Id", "FullName");
            ViewBag.TravelPackageId = new SelectList(packages, "Id", "Name");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                await _bookingService.CreateAsync(booking);
                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null) return NotFound();

            var customers = await _customerService.GetAllAsync();
            var packages = await _packageService.GetAllAsync();

            ViewBag.CustomerId = new SelectList(customers, "Id", "FullName", booking.CustomerId);
            ViewBag.TravelPackageId = new SelectList(packages, "Id", "Name", booking.TravelPackageId);

            return View(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Booking booking)
        {
            if (ModelState.IsValid)
            {
                await _bookingService.UpdateAsync(booking);
                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _bookingService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var booking = await _bookingService.GetByIdAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

    }
}