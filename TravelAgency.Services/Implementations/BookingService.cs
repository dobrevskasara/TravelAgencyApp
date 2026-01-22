using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TravelAgency.Domain.Enums;
using TravelAgency.Domain.Models;
using TravelAgency.Repository.Interfaces;
using TravelAgency.Service.Interfaces;

namespace TravelAgency.Service.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IRepository<Booking> _bookingRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<TravelPackage> _packageRepository;

        public BookingService(
            IRepository<Booking> bookingRepository,
            IRepository<Customer> customerRepository,
            IRepository<TravelPackage> packageRepository)
        {
            _bookingRepository = bookingRepository;
            _customerRepository = customerRepository;
            _packageRepository = packageRepository;
        }

        public async Task CreateAsync(Booking booking)
        {
            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) return;

            _bookingRepository.Delete(booking);
            await _bookingRepository.SaveChangesAsync();
        }

        public async Task<Guid> BookPackageAsync(Guid customerId, Guid travelPackageId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            var package = await _packageRepository.GetByIdAsync(travelPackageId);

            if (customer == null || package == null)
                throw new Exception("Invalid customer or travel package");

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                TravelPackageId = travelPackageId,
                BookingDate = DateTime.UtcNow,
                Status = BookingStatus.Confirmed
            };

            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            return booking.Id;
        }

        public async Task UpdateAsync(Booking booking)
        {
            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();
        }

     
        public async Task<List<Booking>> GetAllAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();

            foreach (var b in bookings)
            {
                b.Customer = await _customerRepository.GetByIdAsync(b.CustomerId);
                b.TravelPackage = await _packageRepository.GetByIdAsync(b.TravelPackageId);
            }

            return bookings;
        }

      
        public async Task<Booking?> GetByIdAsync(Guid id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking != null)
            {
                booking.Customer = await _customerRepository.GetByIdAsync(booking.CustomerId);
                booking.TravelPackage = await _packageRepository.GetByIdAsync(booking.TravelPackageId);
            }

            return booking;
        }
    }
}
