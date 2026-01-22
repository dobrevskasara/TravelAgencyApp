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
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _repository;

        public CustomerService(IRepository<Customer> repository)
        {
            _repository = repository;
        }

        public async Task<List<Customer>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<Customer?> GetByIdAsync(Guid id)
            => await _repository.GetByIdAsync(id);

        public async Task CreateAsync(Customer customer)
        {
            await _repository.AddAsync(customer);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            _repository.Update(customer);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;

            _repository.Delete(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
