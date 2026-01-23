using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DTO;
using TravelAgency.Web.Models;

namespace TravelAgency.Service.Interfaces
{
    public interface IWeatherService
    {
        
        Task<WeatherInfoDto?> GetWeatherAsync(string city);
    }
}
