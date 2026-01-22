using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.Models
{
    public class Itinerary : BaseEntity
    {
        public Guid TravelPackageId { get; set; }

        public virtual TravelPackage? TravelPackage { get; set; }

        public int DayNumber { get; set; }

        public string ActivityDescription { get; set; } = string.Empty;
    }
}
