using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TravelAgency.Domain.DTO;
using TravelAgency.Service.Interfaces;

namespace TravelAgency.Service.Implementations
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "0b623b996c5f9778bce73dad8e93d678";

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherInfoDto?> GetWeatherAsync(string city)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://api.openweathermap.org/data/2.5/weather?q={city}&units=metric&appid={_apiKey}");

                if (!response.IsSuccessStatusCode) return null;

                var json = await response.Content.ReadFromJsonAsync<JsonElement>();

                return new WeatherInfoDto
                {
                    Temperature = json.GetProperty("main").GetProperty("temp").GetDouble(),
                    Humidity = json.GetProperty("main").GetProperty("humidity").GetInt32(),
                    Description = json.GetProperty("weather")[0].GetProperty("description").GetString() ?? "",
                    IconUrl = $"https://openweathermap.org/img/wn/{json.GetProperty("weather")[0].GetProperty("icon").GetString()}@2x.png"
                };
            }
            catch { return null; }
        }
    }
}
