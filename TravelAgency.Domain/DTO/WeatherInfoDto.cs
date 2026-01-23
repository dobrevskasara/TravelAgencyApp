using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DTO
{
    public class WeatherInfoDto
    {
        public double Temperature { get; set; }
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public int Humidity { get; set; }
    }
}
