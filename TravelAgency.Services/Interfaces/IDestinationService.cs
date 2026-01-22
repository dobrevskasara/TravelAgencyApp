using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Web.Models; 

namespace TravelAgency.Service.Interfaces
{
    public interface IDestinationService
    {
        Task<DestinationInfoDto?> GetCountryInfoAsync(string countryName);
    }
}