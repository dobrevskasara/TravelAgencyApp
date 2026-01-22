using System.Net.Http.Json;
using System.Text.Json;
using TravelAgency.Service.Interfaces;
using TravelAgency.Web.Models;

namespace TravelAgency.Service.Implementations
{
    public class DestinationService : IDestinationService
    {
        private readonly HttpClient _httpClient;

        public DestinationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DestinationInfoDto?> GetCountryInfoAsync(string countryName)
        {
            if (string.IsNullOrWhiteSpace(countryName)) return null;

            try
            {
                var response = await _httpClient.GetAsync($"https://restcountries.com/v3.1/name/{countryName.Trim()}?fullText=true");

                if (!response.IsSuccessStatusCode) return null;

                var data = await response.Content.ReadFromJsonAsync<List<JsonElement>>();

                if (data == null || data.Count == 0) return null;

               
                JsonElement country = data[0];

                return new DestinationInfoDto
                {
                    Name = country.GetProperty("name").GetProperty("common").GetString() ?? countryName,
                    Capital = country.TryGetProperty("capital", out var cap) && cap.ValueKind == JsonValueKind.Array && cap.GetArrayLength() > 0
                              ? cap[0].GetString() ?? "N/A"
                              : "N/A",
                    Population = country.GetProperty("population").GetInt32(),
                    Region = country.GetProperty("region").GetString() ?? "N/A",
                    FlagUrl = country.GetProperty("flags").GetProperty("png").GetString() ?? ""
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Error: {ex.Message}");
                return null;
            }
        }
    }
}