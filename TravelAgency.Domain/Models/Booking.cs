using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Domain.Models
{
    public class Booking : BaseEntity
    {
        public Guid CustomerId { get; set; }

        public Guid TravelPackageId { get; set; }

        public DateTime BookingDate { get; set; }

        public BookingStatus Status { get; set; }

        public virtual Customer? Customer { get; set; }
        public virtual TravelPackage? TravelPackage { get; set; }
    }
}
