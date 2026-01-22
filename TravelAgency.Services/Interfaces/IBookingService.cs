using TravelAgency.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Service.Interfaces
{
    public interface IBookingService
    {
        Task<List<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(Guid id);
        Task CreateAsync(Booking booking);
        Task DeleteAsync(Guid id);


        Task<Guid> BookPackageAsync(Guid customerId, Guid travelPackageId);
        Task UpdateAsync(Booking booking);
    }
}
