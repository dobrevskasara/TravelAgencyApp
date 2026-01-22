using TravelAgency.Domain.Models;
using TravelAgency.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Service.Interfaces;


namespace TravelAgency.Service.Implementations
{
    public class TravelPackageService : ITravelPackageService
    {
        private readonly IRepository<TravelPackage> _repository;

        public TravelPackageService(IRepository<TravelPackage> repository)
        {
            _repository = repository;
        }

        public async Task<List<TravelPackage>> GetAllAsync()
            => await _repository.GetAllAsync();


        public async Task CreateAsync(TravelPackage package)
        {
            await _repository.AddAsync(package);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(TravelPackage package)
        {
            _repository.Update(package);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;

            _repository.Delete(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task<TravelPackage?> GetByIdAsync(Guid id)
        {
            return await _repository.GetByIdWithIncludeAsync(id, x => x.Itineraries);
        }
    }
}