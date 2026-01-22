using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.Models;
using TravelAgency.Repository.Interfaces;
using TravelAgency.Service.Interfaces;

namespace TravelAgency.Service.Implementations
{
    public class ItineraryService : IItineraryService
    {
        private readonly IRepository<Itinerary> _repository;
        private readonly IRepository<TravelPackage> _packageRepository;

        public ItineraryService(IRepository<Itinerary> repository, IRepository<TravelPackage> packageRepository)
        {
            _repository = repository;
            _packageRepository = packageRepository;
        }

        public async Task CreateAsync(Itinerary itinerary)
        {
            await _repository.AddAsync(itinerary);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Itinerary itinerary)
        {
            _repository.Update(itinerary);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;

            _repository.Delete(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task<List<Itinerary>> GetAllAsync()
        {
            var itineraries = await _repository.GetAllAsync();

            
            foreach (var item in itineraries)
            {
                
                item.TravelPackage = await _packageRepository.GetByIdAsync(item.TravelPackageId);
            }

            return itineraries;
        }

        public async Task<Itinerary?> GetByIdAsync(Guid id)
        {
            var itinerary = await _repository.GetByIdAsync(id);

            if (itinerary != null)
            {
               
                itinerary.TravelPackage = await _packageRepository.GetByIdAsync(itinerary.TravelPackageId);
            }

            return itinerary;
        }
    }
}
