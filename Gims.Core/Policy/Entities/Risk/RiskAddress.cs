using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Entities.PolicyRisk
{
    public class RiskAddress
    {
        public string Line1 { get; private set; }
        public string? Line2 { get; private set; }
        public string City { get; private set; }
        public string Parish { get; private set; }
        public string Country { get; private set; }

        // GPS coordinates
        public double? Latitude { get; private set; }
        public double? Longitude { get; private set; }

        public RiskAddress(
            string line1,
            string? line2,
            string city,
            string parish,
            string country,
            double? latitude = null,
            double? longitude = null)
        {
            Line1 = line1;
            Line2 = line2;
            City = city;
            Parish = parish;
            Country = country;
            Latitude = latitude;
            Longitude = longitude;
        }

        private RiskAddress() { }
    }

}
