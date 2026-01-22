using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.Models;

namespace TravelAgency.Service.Interfaces
{
    public interface IItineraryService
    {
        Task<List<Itinerary>> GetAllAsync();
        Task<Itinerary?> GetByIdAsync(Guid id);
        Task CreateAsync(Itinerary itinerary);
        Task UpdateAsync(Itinerary itinerary);
        Task DeleteAsync(Guid id);
    }
}
