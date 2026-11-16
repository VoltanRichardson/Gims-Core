using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Customer.Addresses
{
    public sealed class CustomerAddress
    {
        public Guid Id { get; private set; }

        public AddressType AddressType { get; private set; }

        public AddressUsage AddressUsage { get; private set; }

        public bool IsPrimary { get; private set; }

        public string AddressLine1 { get; private set; } = string.Empty;

        public string? AddressLine2 { get; private set; }

        public string? AddressLine3 { get; private set; }

        public string City { get; private set; } = string.Empty;

        public string StateOrProvince { get; private set; } = string.Empty;

        public string Country { get; private set; } = string.Empty;

        public string PostalCode { get; private set; } = string.Empty;
    }
}
