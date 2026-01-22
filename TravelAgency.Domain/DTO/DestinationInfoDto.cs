namespace TravelAgency.Web.Models
{
    public class DestinationInfoDto
    {
        public string Name { get; set; } = "";
        public string Capital { get; set; } = "";
        public int Population { get; set; }
        public string Region { get; set; } = "";

        public string FlagUrl { get; set; } = "";
        public string Currency { get; set; } = string.Empty; 
        public string Languages { get; set; } = string.Empty; 
        public string GoogleMapsUrl { get; set; } = string.Empty;
    }
}
