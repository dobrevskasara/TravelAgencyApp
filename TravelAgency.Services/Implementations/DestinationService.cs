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

            
                string currencyInfo = "N/A";
                if (country.TryGetProperty("currencies", out var currencies))
                {
                  
                    var firstCurrency = currencies.EnumerateObject().FirstOrDefault();
                    if (firstCurrency.Value.ValueKind != JsonValueKind.Undefined)
                    {
                        var name = firstCurrency.Value.GetProperty("name").GetString();
                        var symbol = firstCurrency.Value.GetProperty("symbol").GetString();
                        currencyInfo = $"{name} ({symbol})";
                    }
                }

                
                string languagesInfo = "N/A";
                if (country.TryGetProperty("languages", out var languages))
                {
                    
                    var langList = languages.EnumerateObject().Select(l => l.Value.GetString());
                    languagesInfo = string.Join(", ", langList);
                }

               
                return new DestinationInfoDto
                {
                    Name = country.GetProperty("name").GetProperty("common").GetString() ?? countryName,

                    Capital = country.TryGetProperty("capital", out var cap) && cap.ValueKind == JsonValueKind.Array && cap.GetArrayLength() > 0
                              ? cap[0].GetString() ?? "N/A"
                              : "N/A",

                    Population = country.TryGetProperty("population", out var pop) ? pop.GetInt32() : 0,

                    Region = country.TryGetProperty("region", out var reg) ? reg.GetString() ?? "N/A" : "N/A",

                    FlagUrl = country.GetProperty("flags").GetProperty("png").GetString() ?? "",

                    Currency = currencyInfo,

                    Languages = languagesInfo,

                    GoogleMapsUrl = country.TryGetProperty("maps", out var maps) && maps.TryGetProperty("googleMaps", out var gMaps)
                                    ? gMaps.GetString() ?? ""
                                    : ""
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