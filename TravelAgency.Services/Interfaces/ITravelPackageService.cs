using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TravelAgency.Domain.Models;

namespace TravelAgency.Service.Interfaces
{
    public interface ITravelPackageService
    {
        Task<List<TravelPackage>> GetAllAsync();
        Task<TravelPackage?> GetByIdAsync(Guid id);
        Task CreateAsync(TravelPackage package);
        Task UpdateAsync(TravelPackage package);
        Task DeleteAsync(Guid id);
    }
}

